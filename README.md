# Doctor Patients

A job assessment project by **Mohamed Talaat**.

A doctor can create an account, log in, and manage their own patients. Each doctor sees only their own patients.

## Technologies

| Part | Used |
|---|---|
| Database | SQL Server |
| Back end | ASP.NET Core Web API (.NET 10), Entity Framework Core (Database First), ASP.NET Core Identity, JWT |
| Front end | React, Vite, React Router |
| Photos | Cloudinary |
| API page | Swagger |

## Features

- Register, log in and log out
- Access token with a refresh token that works only once
- Add, list, edit and delete patients
- Upload a patient photo (jpg, jpeg, png, gif or webp)
- Arabic and English text

## Project structure

| Folder | What is inside |
|---|---|
| `Database` | SQL scripts that create the tables |
| `Task` | The ASP.NET Core API: controllers, services, interfaces, DTOs and models |
| `Frontend` | The React website |

The API uses dependency injection, and DTOs for requests and responses. The DTOs are filled by hand, without a mapper library.

## How to run

You need SQL Server, the .NET 10 SDK, and Node.js 20.19+ or 22.12+.

### 1. Database

Create a database named `Task`, then run the scripts in the `Database` folder in this order:

1. `Create Doctor.sql`
2. `Create Patient.sql`
3. `Add DoctorID To Patient.sql`
4. `RefreshToken.sql`
5. `Add Identity Columns To Doctor.sql`
6. `Add Address To Patient.sql`
7. `Use NVARCHAR For Arabic Text.sql`

### 2. API

Set your own values for these settings in `Task/appsettings.json`:

| Setting | Value |
|---|---|
| `ConnectionStrings:TaskDB` | Your SQL Server connection |
| `JWT:Key` | A long random text, at least 32 characters |
| `Cloudinary:CloudName`, `ApiKey`, `ApiSecret` | From your Cloudinary dashboard |

Then run the API:

```
cd Task
dotnet run --launch-profile https
```

Open Swagger at `https://localhost:7270/swagger`.

### 3. Front end

Set the API address in `Frontend/.env.development`:

```
VITE_API_URL=https://localhost:7270
```

If you run the API with IIS Express from Visual Studio, use `https://localhost:44360`.

Then run the website:

```
cd Frontend
npm install
npm run dev
```

Open `http://localhost:5173`.

## API

| Method | Address | What it does | Needs login |
|---|---|---|---|
| POST | `/api/auth/register` | Create a doctor account | No |
| POST | `/api/auth/login` | Log in and get the tokens | No |
| POST | `/api/auth/refresh-token` | Get new tokens | No |
| POST | `/api/auth/logout` | Log out | No |
| GET | `/api/patient` | List the doctor's patients | Yes |
| POST | `/api/patient` | Add a patient | Yes |
| PUT | `/api/patient/{id}` | Edit a patient | Yes |
| DELETE | `/api/patient/{id}` | Delete a patient | Yes |

Refresh and log out need the refresh token in the request.
