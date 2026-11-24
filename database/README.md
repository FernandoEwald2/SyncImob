# Banco de dados

O banco é PostgreSQL e a estrutura é criada **automaticamente** pelas migrations do
Entity Framework (pasta `backend/Migrations`) quando a API sobe.

Tabelas (snake_case):

| Tabela               | Conteúdo                                                        |
|----------------------|-----------------------------------------------------------------|
| `usuarios`           | Usuários do painel (senha com BCrypt)                           |
| `imoveis`            | Imóveis lidos da OLX + ajustes manuais + estado no catálogo      |
| `configuracoes`      | Uma linha só: credenciais da Meta, URL da OLX, automação         |
| `sincronizacao_logs` | Histórico de cada leitura da OLX e de cada envio ao catálogo     |

Nova alteração estrutural:

```powershell
cd backend
$env:ASPNETCORE_ENVIRONMENT="Development"; dotnet ef migrations add NomeDaAlteracao -o Migrations
```
