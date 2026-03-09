# Mini CRM Task

## Description
- **Backend:** A RESTful API built with ASP.NET Core 8 and Entity Framework Core (using SQLite).
- **Frontend:** A single-page application built with Vue 3, Vite, TypeScript, and Bootstrap.

## Prerequisites
Before you begin, ensure you have the following installed on your machine:
- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Node.js](https://nodejs.org/) (v18+)
  
## How to Start the Project

### 1. Starting the Backend (API)
The backend is an ASP.NET Core Web API that uses a SQLite database. 
1. Navigate to the backend project directory:
   cd backend/MiniCrm.Api
   dotnet run

### 2. Starting the Frontend (UI)
The frontend is a Vue 3 application bundled with Vite.
1. Navigate to the frontend directory:
   cd frontend
2. Install the necessary Node dependencies:
   npm install
3. Start the Vite development server:
   npm run dev
   *The frontend will typically start at `http://localhost:5173`.*
