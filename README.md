# Talent API

Talent API is built with .NET 9 and Entity Framework.

## Running the API in Docker
```bash
docker pull tins9trsn/talent-api:latest
docker run -p 5000:8080 tins9trsn/talent-api:latest
```
Then access the endpoints through:

http://localhost:5000/swagger/index.html


## Available Endpoints

GET /talent → List all talents

GET /talent/{id} → Retrieve a single talent by ID

GET /talent/{id}/documents → List documents for a talent

GET /talent/{id}/documents/{documentId} → Retrieve a specific document
