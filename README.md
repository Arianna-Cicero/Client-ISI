# Client ISI - Smart Airport Client

Cliente de console em .NET 8 para interagir com a API do Smart Airport, permitindo autenticação e consulta de voos.

## ?? Pré-requisitos

- .NET 8 SDK
- Servidor da API rodando localmente em `http://localhost:5126`

## ?? Como Executar

1. Clone o repositório:
```bash
git clone https://github.com/Arianna-Cicero/Client-ISI.git
cd Client-ISI
```

2. Execute a aplicação:
```bash
dotnet run
```

## ?? Funcionalidades

### Menu Principal

Ao executar a aplicação, você terá acesso às seguintes opções:

1. **Login** - Autentica o usuário no sistema
2. **Listar voos** - Lista todos os voos disponíveis (requer login)
0. **Sair** - Encerra a aplicação

### 1. Login

Permite fazer login na API fornecendo:
- Username
- Password

Após um login bem-sucedido, um token JWT é armazenado e usado para autenticar as próximas requisições.

**Endpoint:** `POST /api/auth/login`

### 2. Listar Voos

Lista todos os voos disponíveis com as seguintes informações:
- Número do voo
- Aeroporto de origem
- Aeroporto de destino

**Endpoint:** `GET /api/flights`

**Nota:** Esta funcionalidade requer que você esteja autenticado (opção 1).

## ??? Estrutura do Projeto

```
Client-ISI/
??? AuthClient.cs          # Cliente para autenticação
??? FlightClient.cs        # Cliente para operações de voos
??? Program.cs             # Ponto de entrada da aplicação
??? Client.csproj          # Arquivo de projeto .NET
??? Dockerfile             # Configuração Docker
??? README.md              # Este arquivo
```

## ?? Configuração

### Alterar o Endereço da API

Para alterar o endereço base da API, edite a propriedade `BaseAddress` nos arquivos:

**AuthClient.cs:**
```csharp
private static readonly HttpClient _http = new()
{
    BaseAddress = new Uri("http://localhost:5126")
};
```

**FlightClient.cs:**
```csharp
private static readonly HttpClient _http = new()
{
    BaseAddress = new Uri("http://localhost:5126")
};
```

## ?? Docker

O projeto inclui um Dockerfile para containerização:

```bash
# Build da imagem
docker build -t client-isi .

# Executar o container
docker run -it client-isi
```

## ??? Tecnologias Utilizadas

- **.NET 8** - Framework
- **C# 12.0** - Linguagem
- **System.Net.Http.Json** - Serialização JSON
- **HttpClient** - Requisições HTTP

## ?? Exemplo de Uso

```
SMART AIRPORT CLIENT
1 - Login
2 - Listar voos (requer login)
0 - Sair
Opção: 1
Username: admin
Password: ****
Login efetuado com sucesso.

SMART AIRPORT CLIENT
1 - Login
2 - Listar voos (requer login)
0 - Sair
Opção: 2
AA100: 1 -> 2
BA200: 2 -> 3
CA300: 3 -> 1
```

## ?? Contribuição

1. Fork o projeto
2. Crie uma branch para sua feature (`git checkout -b feature/AmazingFeature`)
3. Commit suas mudanças (`git commit -m 'Add some AmazingFeature'`)
4. Push para a branch (`git push origin feature/AmazingFeature`)
5. Abra um Pull Request

## ?? Licença

Este projeto é de código aberto e está disponível para uso educacional.

## ? Autor

Arianna Cicero - [GitHub](https://github.com/Arianna-Cicero)
