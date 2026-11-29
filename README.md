# SyncImob — Canal Pro → Catálogo do WhatsApp Business

Sistema que **lê os anúncios de imóveis publicados pelo Canal Pro** (ZAP Imóveis, OLX ou
feed XML) e **mantém o catálogo do WhatsApp Business atualizado** com eles: cria os novos,
atualiza preço/fotos/descrição quando mudam, remove os que saíram do ar e **não duplica** os
imóveis que já estavam no catálogo.

- **Backend:** .NET 9 (ASP.NET Core Web API) + Entity Framework Core + PostgreSQL
- **Painel:** Angular 20 + Bootstrap 5 (standalone components, signals)
- **Infra:** Docker Compose (Postgres + API + nginx servindo o painel)
- **Custo:** tudo gratuito (Graph API da Meta para catálogo não é cobrada)

---

## Como funciona

```
 Canal Pro → ZAP Imóveis (botão no navegador), página da OLX ou feed XML
        │  1. Ler os anúncios
        ▼
 Base local (PostgreSQL) ── painel: escolher o que vai, ajustar título/preço,
        │                          vincular a produtos que já existem
        │  2. Enviar ao catálogo (só o que mudou)
        ▼
 Catálogo da Meta (Commerce Manager)  ═══  aparece no WhatsApp Business
```

Cada imóvel guarda um *hash* do conteúdo enviado. Só vai para a Meta o que é novo, mudou
ou precisa sair do catálogo. O envio usa a API de lotes (`items_batch`) e o resultado de cada
lote é conferido para marcar os itens rejeitados com a mensagem de erro da Meta.

### É possível? Sim, com estas condições

| Ponto | Situação |
|---|---|
| **Escrever no catálogo do WhatsApp** | ✅ Via Graph API da Meta, **gratuito**. O catálogo precisa estar no **Gerenciador de Comércio (Commerce Manager)** e conectado ao WhatsApp Business. Um catálogo criado só dentro do app no celular **não tem API** — nesse caso crie um catálogo no Commerce Manager e conecte-o ao número (no app: *Ferramentas comerciais → Catálogo*, ou pelo Meta Business Suite). |
| **Ler a OLX** | ⚠️ A OLX **não tem API pública de leitura** de anúncios. O sistema oferece duas formas: **(a) página pública** do perfil/busca da OLX (lê o JSON que a própria página carrega) e **(b) feed XML VRSync**, o formato que CRMs enviam ao Canal Pro. A opção (b) é a mais estável. A (a) pode ser bloqueada pela OLX de tempos em tempos e os termos de uso da OLX restringem acesso automatizado — use com intervalos longos (o padrão é 60 min e há pausas entre as páginas). |
| **Ler a ZAP Imóveis** | ✅ O Canal Pro publica o mesmo anúncio na OLX, ZAP e Viva Real. A ZAP bloqueia leitura por servidores (Cloudflare), então a leitura é feita **pelo navegador do usuário**: um favorito *Enviar ao painel* lê os dados estruturados públicos (schema.org) da página da imobiliária, passa pelas páginas de venda e aluguel com pausa de 1 s e entrega ao painel. Testado com `zapimoveis.com.br/imobiliaria/94880/`: 224 anúncios, todos com preço, fotos, bairro e descrição. |
| **Imóveis no catálogo** | O WhatsApp só aceita catálogo de **produtos**. Cada imóvel vira um produto com título, preço, fotos (até 20), descrição com quartos/banheiros/vagas/área/bairro e link para o anúncio na OLX. |

## Manual de uso

O manual passo a passo, com as telas, fica em [web/public/documentos/Manual-SyncImob.pdf](web/public/documentos/Manual-SyncImob.pdf)
e pode ser baixado no painel (botão **Manual (PDF)** no topo e link na tela de login). O PDF é gerado a partir de
[docs/manual/manual.html](docs/manual/manual.html); o comando para gerar de novo está no começo desse arquivo.

---

## Estrutura de pastas

```
SyncImob/
├── backend/                     API .NET 9
│   ├── Controllers/             Endpoints REST (leves, só delegam)
│   ├── Services/                Regras de negócio (sincronização, imóveis, auth…)
│   ├── Repositories/            Acesso ao banco
│   ├── Models/                  Entidades
│   │   ├── Requests/            DTOs de entrada
│   │   └── Responses/           DTOs de saída
│   ├── Mappings/                Configuração EF (tabelas/colunas)
│   ├── Mapeadores/              Entidade → DTO
│   ├── Integracoes/
│   │   ├── Olx/                 Leitura da OLX (HTML e feed XML VRSync)
│   │   └── Meta/                Cliente da Graph API (catálogo)
│   ├── Workers/                 Sincronização automática em segundo plano
│   ├── Middlewares/             Tratamento de erros
│   ├── Utils/                   Helpers (hash, BCrypt, conversão de valores)
│   ├── Migrations/              Migrations do EF Core
│   └── Dockerfile
├── backend.Tests/               Testes xUnit (parsers e regras)
├── web/                         Painel Angular
│   ├── src/app/
│   │   ├── componentes/         loading-global, mensagens, paginacao, status-badge
│   │   ├── paginas/             login, painel, dashboard, imoveis, imovel-detalhe,
│   │   │                        catalogo, sincronizacoes, configuracoes
│   │   ├── services/            api, auth, guard, interceptors, serviços de cada tela
│   │   └── models/              Tipos TypeScript
│   ├── nginx.conf
│   └── Dockerfile
├── database/                    Documentação do banco
├── docker/gateway/imoveis.conf  Bloco para o Nginx do Gateway (domínio imoveis.localinfo.com.br)
├── docker/vps/backup.sh         Backup diário do banco na VPS
├── docs/DEPLOY.md               Passo a passo da VPS
├── docker-compose.yml           Os 3 containers (banco, API, painel)
├── docker-compose.prod.yml      Ajustes da VPS (sem porta, rede do Gateway)
├── docker-compose.dev.yml       Só o Postgres, para desenvolver
└── .env.example
```

---

## Rodando com Docker (recomendado)

São 3 containers: `imoveis-postgres` (banco só desta aplicação), `imoveis-api` e `imoveis-web` (painel + `/api`).

```powershell
copy .env.example .env      # depois edite as senhas no .env
docker compose up -d --build
```

Abra **http://localhost:8090** e entre com `ADMIN_LOGIN` / `ADMIN_SENHA` do `.env`.

### Na VPS (imoveis.localinfo.com.br, atrás do Gateway)

Passo a passo completo em [docs/DEPLOY.md](docs/DEPLOY.md). Depois da primeira instalação, atualizar é só:

```bash
cd /opt/imoveis
git pull
docker compose up -d --build
```

No `.env` da VPS fica `COMPOSE_FILE=docker-compose.yml:docker-compose.prod.yml`. Com isso o painel não abre
porta nenhuma, entra na rede Docker `gateway`, e o Nginx do Gateway encaminha o domínio para ele
(bloco pronto em [docker/gateway/imoveis.conf](docker/gateway/imoveis.conf)).

## Rodando local para desenvolvimento

Pré-requisitos: .NET SDK 9, Node 20.19+ (ou 22/24), Docker (só para o Postgres).

```powershell
docker compose -f docker-compose.dev.yml up -d   # Postgres em localhost:5432
cd backend; dotnet run                           # API em http://localhost:5080 (Swagger em /swagger)
cd web; npm install; npm start                   # Painel em http://localhost:4200
```

Em desenvolvimento o usuário inicial é `admin` / `admin123` (troque em *Configurações*).
Testes: `dotnet test` na raiz.

---

## Configurando (tela *Configurações*)

### 1. Meta / WhatsApp Business

1. Em [business.facebook.com](https://business.facebook.com) → **Gerenciador de Comércio**, crie
   (ou abra) o catálogo de **E-commerce** e conecte-o ao WhatsApp Business.
   Copie o **ID do catálogo** (aparece na URL / configurações do catálogo).
2. **Configurações do negócio → Usuários → Usuários do sistema** → crie um usuário do sistema
   (Admin), clique em **Adicionar ativos** e dê acesso total ao catálogo.
3. Ainda no usuário do sistema, **Gerar novo token** → escolha um app da sua conta
   (crie um app gratuito em [developers.facebook.com](https://developers.facebook.com) se não tiver)
   com a permissão **`catalog_management`** e validade **"Nunca"**.
4. Cole ID e token no painel e clique em **Salvar e testar conexão**.

### 2. Origem dos anúncios

- **ZAP Imóveis (botão no navegador)** — recomendado para quem cadastra direto no Canal Pro:
  1. Em *Configurações*, escolha essa opção e **arraste o botão _Enviar ao painel_** para a
     barra de favoritos do navegador.
  2. Abra a página da imobiliária na ZAP (ex.: `https://www.zapimoveis.com.br/imobiliaria/94880/`).
  3. Clique no favorito. Ele lê todas as páginas (venda e aluguel) e abre o painel com os
     anúncios; clique em **Importar anúncios**. Permita pop-ups da ZAP se o navegador pedir.
  4. Repita sempre que cadastrar ou alterar imóveis no Canal Pro. As fotos são pedidas à ZAP
     em JPEG 1080 px, formato aceito pela Meta.
- **Página da OLX:** cole a URL da página que lista todos os seus anúncios (perfil da loja /
  anunciante, ou uma busca filtrada). Clique em **Salvar e testar leitura**.
- **Feed XML:** se você usa um CRM imobiliário que publica no Canal Pro, peça a ele a URL do
  feed XML (VRSync) e cole aqui.

### 3. Conferir duplicados (imóveis que já estão no catálogo)

Se o catálogo já tem imóveis cadastrados à mão, abra **Catálogo WhatsApp → Conferir agora**.
O sistema compara cada imóvel ainda não enviado com os produtos do catálogo e dá uma nota de
0 a 100:

- código do anúncio no ID ou no link do produto → 100;
- mesmo preço (+35) ou preço até 5% diferente (+20);
- palavras do nome do produto presentes no imóvel (até +40);
- mesma área citada no nome (+15) e mesmo bairro (+10).

Pares com nota 50 ou mais aparecem lado a lado. Marque e clique em **Vincular selecionados**
(o produto existente passa a ser atualizado pelo anúncio, sem duplicar) ou em **É outro imóvel**.

**Proteção no envio:** antes de criar um produto novo, o envio faz a mesma conferência. Um provável
duplicado **não é enviado** e fica com erro explicando com qual produto se parece, até você
vincular ou confirmar que é outro imóvel. Também dá para vincular um a um pelo botão **Vincular**
da lista de produtos.

### 4. Usuários e perfis

Menu **Usuários** (só para perfis com esse acesso, como o **Administrador**):

- **Perfis:** cada perfil libera uma lista de menus (Dashboard, Imóveis, Catálogo WhatsApp, Sincronizações,
  Configurações, Usuários). O perfil Administrador é do sistema, vê tudo e não pode ser alterado.
- **Usuários:** nome, login, e-mail, perfil, ativo/inativo e senha. Desativar um usuário corta o acesso na hora.
  Só o perfil Administrador ativa/desativa; ninguém desativa a si mesmo; o usuário principal (`ADMIN_LOGIN`) nunca
  é desativado nem sai do perfil Administrador; só administradores alteram usuários do perfil Administrador (inclusive a
  senha) ou dão esse perfil a alguém (`UsuarioService.ConferirAlteracao`).
- A API confere o perfil em cada endpoint (atributo `[Menu]`), lendo do banco a cada requisição: esconder o menu
  não é a única proteção, e mudanças de perfil valem sem novo login.
- A senha vai do navegador para a API em MD5; o banco guarda o BCrypt desse MD5.
- **Esqueci minha senha:** cada usuário pode ter um e-mail (único). Na tela de entrada, o link *Esqueci minha senha*
  envia por SMTP um link de uso único válido por 30 minutos (`/redefinir-senha#token`; o banco guarda só o SHA-256
  do token, reenvio só depois de 5 min, a resposta não revela se o e-mail existe). Ao redefinir, as sessões abertas
  caem (`versao_sessao` dentro do token) e o dono recebe um aviso por e-mail. Configuração: `SMTP_*`,
  `EMAIL_REMETENTE` e `URL_PAINEL` no `.env` (pode ser o mesmo SMTP do Gateway; ver docs/DEPLOY.md).
- Esqueceu a senha do admin e não tem e-mail: `ADMIN_REDEFINIR_SENHA=true` no `.env` (ver docs/DEPLOY.md).
- **Sessão por inatividade:** cada token vale `SESSAO_MINUTOS` (padrão 15). Enquanto o usuário mexe no painel
  (mouse, teclado, toque), o painel troca o token em `POST /api/Auth/renovar`, no máximo uma vez por minuto; parado,
  ninguém renova e o token vence. No último minuto aparece um aviso com contagem; ao vencer, volta ao login.
  A própria API recusa o token vencido, então a regra vale mesmo fora do painel.

### 5. Automação

Ligue **Sincronização automática** e escolha o intervalo (mínimo 15 min). A API faz
*Ler OLX → Enviar ao catálogo* sozinha nesse intervalo. Com a origem *ZAP Imóveis (botão no navegador)*,
a automação só envia ao catálogo o que mudou — a leitura é feita pelo favorito.

---

## Endpoints principais

| Método | Rota | Descrição |
|---|---|---|
| POST | `/api/Auth/login` | Login (JWT) |
| GET | `/api/Sincronizacao/dashboard` | Resumo |
| POST | `/api/Sincronizacao/importar-olx` | Lê a OLX |
| POST | `/api/Sincronizacao/importar-navegador` | Recebe os anúncios enviados pelo favorito (ZAP / Viva Real / OLX) |
| POST | `/api/Sincronizacao/enviar-catalogo` | Envia mudanças ao catálogo |
| POST | `/api/Sincronizacao/completa` | Os dois acima |
| GET | `/api/Imovel` | Lista (filtros + paginação) |
| PUT | `/api/Imovel/{id}` | Ajustes manuais |
| PUT | `/api/Imovel/{id}/vincular` | Vincula a produto existente |
| POST | `/api/Imovel/importar-url` | Importa anúncio avulso |
| GET | `/api/Catalogo/produtos` | Produtos do catálogo (Meta) |
| GET | `/api/Catalogo/conferencia` | Prováveis duplicados entre imóveis e produtos do catálogo |
| POST | `/api/Catalogo/conferencia/vincular` | Vincula vários de uma vez |
| PUT | `/api/Imovel/{id}/confirmar-novo` | Confirma que não é duplicado |
| GET/PUT | `/api/Configuracao` | Configurações |
| GET | `/api/Auth/eu` | Usuário logado, perfil e menus liberados |
| POST | `/api/Auth/esqueci-senha` | Envia o link de redefinição (resposta sempre igual) |
| POST | `/api/Auth/verificar-link-senha` | Confere se o link ainda vale |
| POST | `/api/Auth/redefinir-senha` | Grava a nova senha (MD5) pelo link |
| PUT | `/api/Auth/meus-dados` | Nome e e-mail do usuário logado |
| POST | `/api/Auth/renovar` | Novo token para quem continua usando o painel |
| POST | `/api/Auth/alterar-senha` | Troca a própria senha (MD5) |
| GET/POST/PUT | `/api/Usuario` | Cadastro de usuários |
| GET/POST/PUT/DELETE | `/api/Perfil` | Perfis de acesso (`/api/Perfil/menus` lista os menus) |

Documentação completa no Swagger (`/swagger`).

---

## Repositório

https://github.com/FernandoEwald2/SyncImob

O `.env` (com senhas) está no `.gitignore` e não é enviado.
