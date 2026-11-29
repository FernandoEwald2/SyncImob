# Colocando em produção (VPS do Gateway)

A aplicação roda na **mesma VPS do Gateway** (painel.localinfo.com.br), em 3 containers próprios:

```
Usuário ─HTTPS─► Cloudflare ─► VPS: Nginx do Gateway (80/443) ──rede "gateway"──► imoveis-web (painel + /api)
                                                                                      │ rede "imoveis"
                                                                                      ▼
                                                                                 imoveis-api ──► imoveis-postgres
```

- O banco é **só desta aplicação** (`imoveis-postgres`, volume `imoveis-postgres-data`). Nada é compartilhado
  com o banco do Gateway.
- Nenhuma porta nova é aberta na VPS. Quem recebe o acesso é o Nginx do Gateway, que já tem o certificado
  `*.localinfo.com.br` da Cloudflare e as proteções (limite por IP, login, Authenticated Origin Pulls).
- Só o `imoveis-web` entra na rede `gateway`. API e banco ficam na rede interna `imoveis`.

---

## 1. Cloudflare: novo subdomínio

Em **DNS → Records**, crie:

| Tipo | Nome | Conteúdo | Proxy |
|---|---|---|---|
| A | `imoveis` | IP da VPS (o mesmo do painel) | **Proxied** (nuvem laranja) |

O certificado de origem do Gateway já cobre `*.localinfo.com.br`, então não precisa gerar outro.

## 2. Gateway: encaminhar o novo domínio

No projeto do Gateway, cole o conteúdo de [`docker/gateway/imoveis.conf`](../docker/gateway/imoveis.conf)
**no fim** de `docker/nginx/producao/servidores.conf.template`, faça commit e, na VPS:

```bash
cd /opt/gateway
git pull
docker compose -f docker-compose.yml -f docker-compose.prod.yml up -d    # recria o Nginx com o template novo
docker exec gateway-nginx nginx -t
```

O bloco resolve `imoveis-web` a cada requisição. Por isso o Gateway sobe normal mesmo antes de a aplicação de
imóveis existir (só esse domínio responde 502 até ela subir).

## 3. Primeira instalação na VPS

```bash
cd /opt
git clone https://github.com/FernandoEwald2/SyncImob.git imoveis
cd imoveis

cp .env.example .env
nano .env
```

No `.env`:

- **descomente** `COMPOSE_FILE=docker-compose.yml:docker-compose.prod.yml` (é o que liga o modo VPS);
- `BANCO_SENHA` → `openssl rand -hex 24`;
- `JWT_CHAVE` → `openssl rand -base64 48`;
- `ADMIN_LOGIN` / `ADMIN_SENHA` → o primeiro usuário do painel.

Suba:

```bash
docker compose up -d --build
docker compose ps
```

Na primeira subida a API cria as tabelas e o usuário administrador. Abra **https://imoveis.localinfo.com.br**.

> A rede `gateway` precisa existir (ela é criada pelo compose do Gateway). Se aparecer
> `network gateway declared as external, but could not be found`, suba o Gateway primeiro.

## 4. Atualizar (toda vez que tiver versão nova)

```bash
cd /opt/imoveis
git pull
docker compose up -d --build
```

Só os containers que mudaram são recriados. O banco fica no volume e não é apagado.

## 5. E-mail do "Esqueci minha senha"

O painel envia o link de redefinição de senha por SMTP. O mais simples é usar o mesmo SMTP do Gateway:
copie as linhas abaixo do `.env` do Gateway para o `/opt/imoveis/.env`:

```bash
grep -E "^(SMTP_HOST|SMTP_PORTA|SMTP_USUARIO|SMTP_SENHA|EMAIL_REMETENTE)=" /opt/gateway/.env >> /opt/imoveis/.env
cd /opt/imoveis && docker compose up -d
```

(Ajuste `/opt/gateway` se o Gateway estiver em outra pasta.) Os links apontam para `https://imoveis.localinfo.com.br`
(`URL_PAINEL`, já definido no `docker-compose.prod.yml`). Com o relay do Google Workspace autorizado pelo IP da VPS,
não precisa de usuário nem senha. Sem `SMTP_HOST`, o envio fica desligado e o log da API mostra um aviso.

Depois, cada usuário cadastra o próprio e-mail em **Minha conta** (ou o administrador, em **Usuários → Editar**).

## 6. Backup diário do banco

```bash
chmod +x docker/vps/backup.sh
sudo crontab -e
# adicione:
40 3 * * * /opt/imoveis/docker/vps/backup.sh >> /var/log/imoveis-backup.log 2>&1
```

Guarda 14 dias em `/var/backups/imoveis`. A limpeza semanal do Docker do Gateway (`limpar-docker.sh`) também
serve para esta aplicação.

## Manutenção

| Tarefa | Como |
|---|---|
| Ver logs | `docker logs imoveis-api` (ou `imoveis-web`, `imoveis-postgres`). Já rotacionados: 3 × 10 MB. |
| Reiniciar | `docker compose restart` |
| E-mail não chega | `docker logs imoveis-api 2>&1 | grep -i e-mail`: aparece "Envio de e-mail desligado" (falta `SMTP_HOST`/`EMAIL_REMETENTE`) ou "Falha ao enviar" (servidor SMTP recusou; confira o relay e o remetente). |
| Esqueci a senha do painel | Com e-mail cadastrado no usuário: **Esqueci minha senha** na tela de entrada. Sem e-mail (ou sem SMTP), no `.env`: `ADMIN_SENHA=senha-nova` e `ADMIN_REDEFINIR_SENHA=true`. Rode `docker compose up -d`, entre no painel com a senha nova e volte `ADMIN_REDEFINIR_SENHA=false` (enquanto for true, cada reinício troca a senha de novo). |
| Parar sem apagar nada | `docker compose down` (o volume do banco continua) |
| Swagger (só para testes) | `SWAGGER_ENABLED=true` no `.env`, `docker compose up -d`, abra `/swagger`. Volte para `false` depois. |
| Abrir o banco | `docker exec -it imoveis-postgres sh -c 'psql -U "$POSTGRES_USER" -d "$POSTGRES_DB"'` |
| Restaurar backup | `gunzip -c /var/backups/imoveis/ARQUIVO.sql.gz \| docker exec -i imoveis-postgres sh -c 'psql -U "$POSTGRES_USER" -d "$POSTGRES_DB"'` |

## Problemas comuns

| Sintoma | Causa provável |
|---|---|
| 502 em imoveis.localinfo.com.br | Containers parados (`docker compose ps`) ou `imoveis-web` fora da rede `gateway` (faltou `COMPOSE_FILE` no `.env`). |
| Cloudflare 522/521 só neste domínio | Registro DNS sem nuvem laranja ou bloco do passo 2 não aplicado no Gateway. |
| Cloudflare 524 ao enviar ao catálogo | O envio passou de 100 s (limite da Cloudflare). O envio continua no servidor; recarregue a tela depois de alguns minutos. |
| API reinicia em loop | `docker logs imoveis-api`: normalmente `JWT_CHAVE` com menos de 32 caracteres ou senha do banco trocada depois da primeira subida. |
| Favorito da ZAP não abre o painel | O favorito guarda o endereço de quando foi arrastado: arraste de novo a partir de *Configurações* em https://imoveis.localinfo.com.br. |
