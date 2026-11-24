# WhatsApp Sheila — OLX → Catálogo do WhatsApp Business

Sistema que **lê os anúncios de imóveis da OLX** (Canal Pro / perfil do anunciante) e
**mantém o catálogo do WhatsApp Business atualizado** com eles: cria os novos, atualiza
preço/fotos/descrição quando mudam e remove os que saíram da OLX.

- **Backend:** .NET 9 (ASP.NET Core Web API) + Entity Framework Core + PostgreSQL
- **Painel:** Angular 20 + Bootstrap 5 (standalone components, signals)
- **Infra:** Docker Compose (Postgres + API + nginx servindo o painel)
- **Custo:** tudo gratuito (Graph API da Meta para catálogo não é cobrada)

---

## Como funciona

```
 OLX (página do anunciante ou feed XML do Canal Pro)
        │  1. Ler OLX  (manual ou automático)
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
| **Imóveis no catálogo** | O WhatsApp só aceita catálogo de **produtos**. Cada imóvel vira um produto com título, preço, fotos (até 20), descrição com quartos/banheiros/vagas/área/bairro e link para o anúncio na OLX. |

---

## Estrutura de pastas

```
WatsAppSheila/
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
├── docker-compose.yml           Produção (tudo em containers)
├── docker-compose.dev.yml       Só o Postgres, para desenvolver
└── .env.example
```

---

## Rodando com Docker (recomendado)

```powershell
copy .env.example .env      # depois edite as senhas no .env
docker compose up -d --build
```

Abra **http://localhost:8080** e entre com `ADMIN_LOGIN` / `ADMIN_SENHA` do `.env`.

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

### 2. OLX

- **Página da OLX:** cole a URL da página que lista todos os seus anúncios (perfil da loja /
  anunciante, ou uma busca filtrada). Clique em **Salvar e testar leitura**.
- **Feed XML:** se você usa um CRM imobiliário que publica no Canal Pro, peça a ele a URL do
  feed XML (VRSync) e cole aqui.

### 3. Vincular produtos que já existem

Se o catálogo já tem imóveis cadastrados à mão, abra **Catálogo WhatsApp**, clique em
**Vincular** no produto e escolha o imóvel da OLX correspondente. O produto existente passa a
ser atualizado pela OLX, sem duplicar.

### 4. Automação

Ligue **Sincronização automática** e escolha o intervalo (mínimo 15 min). A API faz
*Ler OLX → Enviar ao catálogo* sozinha nesse intervalo.

---

## Endpoints principais

| Método | Rota | Descrição |
|---|---|---|
| POST | `/api/Auth/login` | Login (JWT) |
| GET | `/api/Sincronizacao/dashboard` | Resumo |
| POST | `/api/Sincronizacao/importar-olx` | Lê a OLX |
| POST | `/api/Sincronizacao/enviar-catalogo` | Envia mudanças ao catálogo |
| POST | `/api/Sincronizacao/completa` | Os dois acima |
| GET | `/api/Imovel` | Lista (filtros + paginação) |
| PUT | `/api/Imovel/{id}` | Ajustes manuais |
| PUT | `/api/Imovel/{id}/vincular` | Vincula a produto existente |
| POST | `/api/Imovel/importar-url` | Importa anúncio avulso |
| GET | `/api/Catalogo/produtos` | Produtos do catálogo (Meta) |
| GET/PUT | `/api/Configuracao` | Configurações |

Documentação completa no Swagger (`/swagger`).

---

## Publicando no GitHub

```powershell
git remote add origin https://github.com/SEU_USUARIO/SEU_REPOSITORIO.git
git push -u origin main
```

O `.env` (com senhas) está no `.gitignore` e não é enviado.
