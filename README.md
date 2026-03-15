# Jukebox Smart Environments API

Backend em **ASP.NET Core Web API** para gestão de:
- Ambientes inteligentes (Smart Environments) e leituras de sensores (IoT);
- Músicas e coleções de música;
- Utilizadores com autenticação e roles (`ADMIN` / `USER`);
- Integração com serviço externo de meteorologia (IPMA) e exposição adicional via SOAP.

## Autores

- Hugo Lopes – 30516  
- Cláudio Fernandes – 30517  

---

## Arquitetura Lógica

A solução segue uma arquitetura em camadas:

- **Controllers (API REST + SOAP)**  
  - `AuthController`, `UsersController`, `MusicsController`, `CollectionsController`,  
    `EnvironmentsController`, `SensorReadingsController`.
- **Services**
  - `AuthService` (emissão/validação de JWT),  
  - `WeatherService` (integra IPMA via HTTP),  
  - `JukeboxSoapService` (exposição SOAP via SoapCore).
- **Repositories (ADO.NET, sem Entity Framework)**  
  - `IEnvironmentRepository`, `ICollectionRepository`, `IMusicRepository`,  
    `ICollectionMusicRepository`, `IMusicExternalMetadataRepository`,  
    `ISensorReadingRepository`, `IUserRepository`.
- **Persistência**
  - SQL Server, acesso via `Microsoft.Data.SqlClient` e `SqlCommand`/`SqlDataReader`.

---

## Tecnologias Principais

- ASP.NET Core Web API (.NET)
- SQL Server (ADO.NET – **sem** Entity Framework)
- Autenticação JWT (roles: `ADMIN`, `USER`)
- Swagger / OpenAPI (com esquema Bearer configurado)
- Integração externa com IPMA (meteorologia)
- SOAP com **SoapCore** (`/soap/jukebox.svc`)

---

## API na Cloud (Azure)

A API foi publicada num **Azure App Service**:

- **URL público**:  
  `https://jukebox-api-isi-fmhzchchcggsbwam.francecentral-01.azurewebsites.net`

### Publicação / Deploy (resumo do processo)

1. Criação de um **App Service** no Azure:  
   - Runtime: ASP.NET Core  
   - Região: `France Central`  
   - Nome: `jukebox-api-isi`.
2. Configuração da **connection string** `JukeboxConnection` no Azure (Application settings),  
   apontando para o SQL Server remoto.
3. Ativação do **deploy** a partir do Visual Studio:  
   - `Build` da solução em modo `Release`;  
   - `Publish` para Azure App Service, selecionando o recurso `jukebox-api-isi`;  
   - Confirmação do perfil de publicação e conclusão do deploy.
4. Validação da API na cloud via Swagger:  
   - Aceder a  
     `https://jukebox-api-isi-fmhzchchcggsbwam.francecentral-01.azurewebsites.net/swagger`  
   - Testar endpoints protegidos usando o botão **Authorize** com token JWT.

---

## Endpoints de Destaque

- **Autenticação**
  - `POST /api/Auth/login` – devolve token JWT.
  - `GET /api/Auth/me` – devolve claims do utilizador autenticado.
- **Utilizadores (ADMIN)**
  - `GET /api/Users`
  - `POST /api/Users`
- **Músicas & Coleções**
  - `GET /api/Musics`, `GET /api/Musics/{id}`
  - `GET /api/Musics/search?title=...`
  - `GET /api/Musics/{id}/external-metadata`
  - `GET /api/Collections`
  - `GET /api/Collections/{id}/musics`
  - `POST /api/Collections/{collectionId}/musics/{musicId}`
- **Ambientes & Sensores**
  - `GET /api/Environments`
  - `GET /api/Environments/{id}/status`  
    (ambiente + última leitura + meteorologia IPMA)
  - `POST /api/SensorReadings`
  - `GET /api/SensorReadings/environment/{environmentId}/latest?count=N`
- **SOAP**
  - `POST /soap/jukebox.svc`  
    (serviço `IJukeboxSoapService` exposto via SoapCore).

---

## Segurança

- Login via `POST /api/Auth/login` (email/password).
- Resposta inclui **token JWT** com role (`ADMIN`/`USER`).
- Endpoints protegidos com `[Authorize]` e `[Authorize(Roles = "ADMIN")]`.
- Swagger configurado com esquema **Bearer** (botão _Authorize_ → `Bearer <token>`).

---

## Testes Automatizados

Foi criado o projeto `Jukebox.Api.Tests` com:

- **xUnit** para testes unitários;
- **Moq** para simular repositórios e serviços (`IEnvironmentRepository`, `ICollectionRepository`, `IMusicRepository`, `ISensorReadingRepository`, `IUserRepository`, `IAuthService`, `IWeatherService`, etc.).

Foram implementados testes para os principais controladores (`Environments`, `Collections`, `Musics`, `SensorReadings`, `Users`, `Auth`), cobrindo:

- caminhos de sucesso (`200`, `201`, `204`);
- erros de validação (`400`);
- recursos inexistentes (`404`);
- problemas de permissão (`401`, `403`);
- erros internos simulados (`500`).

A execução dos testes (via Test Explorer do Visual Studio) termina com **todos os testes a passarem com sucesso**, garantindo maior confiança na qualidade e robustez da API.
"# Jukebox" 
