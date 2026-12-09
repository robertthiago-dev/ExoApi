# ExoApi

API REST em C# para gerenciamento de projetos, com ASP.NET Core, Entity Framework Core e SQL Server. As requisições e respostas com corpo usam JSON.

## Banco e arquitetura

O anexo didático cria o banco `Chapter` para um exemplo de livros. Para a atividade de projetos, execute `database/db.sql`, que cria o banco `ExoApi` com as tabelas `Projetos` e `Usuarios`. Os projetos têm ID automático, nome obrigatório e descrição opcional. Os usuários têm e-mail único, hash da senha e perfil.

| Pasta | Responsabilidade |
|---|---|
| Controllers | Receber requisições, aplicar autorização e retornar status HTTP |
| Services | Consultar, cadastrar, atualizar e excluir projetos, além de validar credenciais e emitir tokens |
| Data | Mapear entidades e acessar o SQL Server |
| Models | Definir entidades e contratos das requisições e respostas |

## Configuração no Windows

1. Instale o Visual Studio 2019 atualizado, com a carga de trabalho ASP.NET e desenvolvimento Web, e o SDK do .NET 5. A versão do framework atende ao ambiente didático pedido. O .NET 5 já saiu de suporte e este projeto é para execução local.
2. No SSMS, conecte-se à instância do SQL Server e execute `database/db.sql`.
3. Abra a solução no Visual Studio. Use o PowerShell na pasta que contém `ExoApi.csproj` para executar os comandos abaixo. Substitua `localhost\SQLEXPRESS` pelo nome da instância usada no SSMS. O exemplo usa autenticação do Windows.

```powershell
dotnet user-secrets set "ConnectionStrings:ExoApi" "Server=localhost\SQLEXPRESS;Database=ExoApi;Integrated Security=True;"
$jwtBytes = New-Object byte[] 32
$rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
$rng.GetBytes($jwtBytes)
$rng.Dispose()
dotnet user-secrets set "Jwt:Chave" ([Convert]::ToBase64String($jwtBytes))
dotnet dev-certs https --trust
dotnet build
```

## Criar contas de teste

No mesmo PowerShell, execute o bloco abaixo. Escolha senhas diferentes com pelo menos 12 caracteres. O comando cria o usuário e grava um hash no SQL Server.

```powershell
$env:ASPNETCORE_ENVIRONMENT = "Development"
$env:DOTNET_ENVIRONMENT = "Development"
$contas = @(
    @{ Email = "admin@exemplo.test"; Perfil = "Administrador" },
    @{ Email = "usuario@exemplo.test"; Perfil = "Usuario" }
)
foreach ($conta in $contas) {
    $senha = Read-Host "Senha para $($conta.Email)" -AsSecureString
    try {
        $env:EXOAPI_NOVA_SENHA = [System.Net.NetworkCredential]::new("", $senha).Password
        dotnet run --no-launch-profile -- criar-usuario $conta.Email $conta.Perfil
        if ($LASTEXITCODE -ne 0) { throw "Falha ao criar a conta." }
    }
    finally {
        Remove-Item Env:EXOAPI_NOVA_SENHA -ErrorAction SilentlyContinue
    }
}
```

Pressione **F5** no Visual Studio ou execute `dotnet run` e abra `https://localhost:5001/swagger`. Se a porta estiver ocupada, atualize-a no perfil em `Properties/launchSettings.json`.

## Rotas e respostas

| Método e rota | Permissão | Respostas |
|---|---|---|
| POST /api/auth/login | Pública | 200 com token, 400 para JSON inválido, 401 para credenciais inválidas |
| GET /api/projetos | Pública | 200 com a lista, inclusive vazia |
| GET /api/projetos/{id} | Pública | 200 com o projeto, 404 para ID inexistente |
| POST /api/projetos | Usuário autenticado | 201 com o projeto e cabeçalho Location, 400 ou 401 |
| PUT /api/projetos/{id} | Usuário autenticado | 204, 400, 401, 404 ou 409 |
| DELETE /api/projetos/{id} | Administrador | 204, 401, 403, 404 ou 409 |

Erros inesperados geram 500 com mensagem genérica. A aplicação registra a exceção no servidor. O código 409 indica um conflito de atualização ou exclusão concorrente. O token expira em 30 minutos.

## Roteiro de teste no Swagger

1. Execute o GET de listagem e confirme 200.
2. Tente excluir sem token e confirme 401.
3. Use o login com a conta de perfil Usuario. Copie só o valor de `accessToken` e cole em **Authorize**.
4. Cadastre com o JSON abaixo e confirme 201. Guarde o ID do projeto.
5. Consulte o ID, altere o nome com PUT e consulte novamente para verificar o valor atualizado. Um nome vazio no POST deve retornar 400.
6. Tente excluir o projeto com o token de Usuario e confirme 403.
7. Faça login como Administrador, substitua o token em **Authorize**, exclua o projeto e confirme 204. Consulte novamente o ID e confirme 404.

```json
{
  "nome": "Controle de estoque",
  "descricao": "Projeto de demonstração da ExoApi."
}
```

O login aceita um JSON com `email` e `senha`. No Insomnia ou Postman, envie o token no cabeçalho `Authorization: Bearer <accessToken>`.

## Entrega

Crie um repositório público vazio no GitHub. Na pasta descompactada, rode os comandos abaixo com a URL do seu repositório.

```powershell
git init
git add .
git commit -m "Implementa API de gerenciamento de projetos"
git branch -M main
git remote add origin https://github.com/SEU-USUARIO/ExoApi.git
git push -u origin main
```

Confira em uma janela anônima se o repositório abre e mostra a solução, o script SQL e este README. Copie a URL do repositório para a atividade no AVA.
