# Robot Simulator API

## Overview
This project is a RESTful Web API built using ASP.NET Core that simulates a robot operating within a grid-based environment. The API allows users to send commands to a robot, manage maps, and validate movements through defined endpoints.

The project focuses on backend development, API design, and implementing structured architecture with proper testing.

---

## Features
- RESTful API for robot control
- Map management and coordinate validation
- Robot command execution (move, turn, etc.)
- Separation of concerns using N-Tier architecture
- Basic authentication and authorization
- Endpoint testing using Postman

---

## Technologies Used
- ASP.NET Core Web API
- C#
- Entity Framework / Persistence layer
- Postman (API testing)
- JSON for data exchange

---

## Project Structure
- `Controllers/` – API endpoints (Maps, Robot Commands)
- `Models/` – Data models
- `Persistence/` – Data access layer
- `Authentication/` – Basic authentication handler
- `Program.cs` / `Startup.cs` – Application configuration
- `db-schema.sql` – Database schema

---

## API Endpoints

### Maps
- `GET /api/maps` – Retrieve all maps  
- `GET /api/maps/square` – Retrieve square maps  
- `GET /api/maps/{id}` – Retrieve map by ID  
- `GET /api/maps/{id}/{x}-{y}` – Check if a coordinate is valid  

### Robot Commands
- `GET /api/robot-commands` – Get all commands  
- `GET /api/robot-commands/move` – Get movement commands only  
- `GET /api/robot-commands/{id}` – Get command by ID  

---

## How to Run

1. Open the project in Visual Studio or VS Code  
2. Restore dependencies:
```
dotnet restore
```
3. Run the application:
```
dotnet run
```
4. Access the API via:
```
https://localhost:<port>/api/
```

5. Use Postman to test endpoints

---

## Authentication
- Basic authentication is implemented
- Users are stored securely with hashed passwords
- Endpoints are protected using authorization policies

---

## Testing
- All endpoints were tested using Postman
- Requests include:
  - Retrieving maps and commands
  - Validating coordinates
  - Sending authenticated requests

---

## Challenges
- Designing a clean API structure
- Implementing authentication securely
- Managing routing and parameter handling
- Ensuring all endpoints worked correctly in Postman

---

## Future Improvements
- Add full CRUD operations for maps and commands  
- Implement robot movement simulation logic  
- Add frontend interface for visual simulation  
- Improve error handling and validation  

---

## Key Learnings
- Building and structuring a RESTful API  
- Working with ASP.NET Core and controllers  
- Implementing authentication and authorization  
- Testing APIs effectively using Postman  
- Designing scalable backend systems  
