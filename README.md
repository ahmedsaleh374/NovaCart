# 🛒 NovaCart - Scalable Microservices E-Commerce Platform

<p align="center">
  <img src="https://img.shields.io/badge/.NET-9-blue" />
  <img src="https://img.shields.io/badge/Architecture-Microservices-orange" />
  <img src="https://img.shields.io/badge/Pattern-CQRS-green" />
  <img src="https://img.shields.io/badge/Communication-gRPC-purple" />
  <img src="https://img.shields.io/badge/MessageBroker-RabbitMQ-yellow" />
  <img src="https://img.shields.io/badge/Cache-Redis-red" />
  <img src="https://img.shields.io/badge/Database-PostgreSQL-blue" />
  <img src="https://img.shields.io/badge/Container-Docker-blue" />
</p>

---

## 📌 Overview

**NovaCart** is a production-ready **E-Commerce Backend System** built using modern **Microservices Architecture**.

The system is designed for **scalability, performance, and maintainability**, simulating real-world enterprise-level backend systems.

🚀 The platform is actively evolving, with upcoming enhancements focused on **security, authentication, and system hardening**.

---

## 🧠 System Design

```mermaid
flowchart LR
    Client --> APIGateway

    APIGateway --> CatalogService
    APIGateway --> BasketService
    APIGateway --> DiscountService
    APIGateway --> OrderingService

    BasketService -->|gRPC Call| DiscountService
    OrderingService -->|Event Bus| RabbitMQ

    RabbitMQ --> OrderingService

    CatalogService --> MongoDB
    BasketService --> Redis
    DiscountService --> PostgreSQL
    OrderingService --> SQLServer

    subgraph Infrastructure
        RabbitMQ
        Redis
        MongoDB
        PostgreSQL
        SQLServer
    end
```

---

## 🏗️ Architecture

* **API Gateway** → Ocelot routing layer
* **Catalog Service** → Product management (MongoDB)
* **Basket Service** → Shopping cart (Redis + gRPC integration)
* **Discount Service** → Discount logic using PostgreSQL (managed via pgAdmin4) with gRPC communication
* **Ordering Service** → Order processing (SQL Server + Event-driven architecture)
* **Event Bus** → RabbitMQ (MassTransit)

---

## ⚡ gRPC Communication

The system uses **gRPC** for high-performance communication between internal services.

### 📌 Use Case

* Basket Service calls Discount Service via gRPC to apply discounts in real-time.

### 🚀 Benefits

* High performance (HTTP/2 + binary protocol)
* Strongly typed contracts
* Low latency communication
* Efficient service-to-service interaction

---

## 🧱 Tech Stack

| Category         | Technology                      |
| ---------------- | ------------------------------- |
| Backend          | ASP.NET Core (.NET 9)           |
| Architecture     | Clean Architecture + CQRS       |
| Communication    | REST APIs + gRPC                |
| Messaging        | MassTransit + RabbitMQ          |
| Databases        | SQL Server, MongoDB, PostgreSQL |
| Caching          | Redis                           |
| Logging          | Serilog + Elasticsearch         |
| Containerization | Docker + Docker Compose         |

---

## 📂 Project Structure

```bash
ECommerce.sln
│
├── APIGateway/
├── Services/
│   ├── Basket/
│   ├── Catalog/
│   ├── Discount/
│   └── Ordering/
│
├── Infrastructure/
│   ├── Common.Logging/
│   └── EventBus.Messages/
│
└── docker-compose.yml
```

---

## ⚙️ Key Features

* 🔥 Microservices Architecture
* 🔄 API Gateway (Ocelot)
* ⚡ High-performance gRPC communication
* 📡 REST APIs for external access
* 📩 Event-driven architecture (RabbitMQ)
* ⚡ Redis caching
* 🧠 CQRS with MediatR
* 📊 Centralized logging
* 🐳 Dockerized environment

---

## 🔐 Security & Authentication (Planned)

The next phase will introduce a complete **security layer** including:

* 🔑 JWT Authentication
* 🔄 Refresh Tokens
* 👥 Role-Based Access Control (RBAC)
* 🔐 API Gateway security enforcement
* 🛡️ Secure service-to-service communication

---

## 🚀 What Will Be Added Next

* 🔐 Full authentication system (JWT + Identity)
* 👥 Role management (Admin / Customer)
* 💳 Payment integration
* 🛍️ Frontend application (React / Angular)
* 📊 Monitoring tools (Prometheus + Grafana)
* ☁️ Cloud deployment (Azure / AWS)
* 🔁 CI/CD pipeline

---

## 🐳 Getting Started

### 1. Clone the Repository

```bash
git clone https://github.com/your-username/novacart.git
cd novacart
```

---

### 2. Run with Docker

```bash
docker-compose up --build
```

---

### 3. Access API Gateway

```bash
http://localhost:8000
```

---

## 📡 API Documentation

Swagger available at:

```bash
/swagger/index.html
```

---

## 📊 Why This Project Matters

This project demonstrates:

* Real-world Microservices Architecture
* gRPC-based service communication
* Event-driven systems
* Scalable backend design
* Production-ready practices

---

## 👨‍💻 Author

Ahmed Mohamed Saleh
Junior .NET Backend Developer

🔗 GitHub: https://github.com/ahmedsaleh374

---

## ⭐ Support

If you like this project, give it a ⭐ on GitHub!

---

## 📜 License

MIT License
