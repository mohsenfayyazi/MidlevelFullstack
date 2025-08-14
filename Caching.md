# Caching & System Design — High‑Traffic Ticketing Platform

This document explains how to design a scalable, fault‑tolerant ticketing system for thousands of concurrent users, and the Redis caching strategy used to keep it fast and reliable.

---

## 1. System Design (Cloud Services for Scalability & Fault Tolerance)

**Key Principles**:
- **High Scalability**: Use load balancers and auto‑scaling app servers.
- **Fault Tolerance**: Deploy across multiple availability zones.
- **Decoupling**: Use message queues for background processing.
- **Low Latency**: Use Redis caching for frequently accessed data.

**Proposed Cloud Architecture**:
- **API Gateway** → routes all requests securely.
- **Load Balancer (LB)** → distributes traffic to multiple API servers.
- **Application Servers** → run ticketing logic (containerized in ECS/EKS).
- **Redis Cache** → stores hot data and availability counters.
- **Database** → Aurora PostgreSQL or DynamoDB for persistent storage.
- **Message Queue (SQS/Kafka)** → processes orders and payments asynchronously.

```mermaid
flowchart LR
  subgraph Edge
    C[Client Web/Mobile] -->|HTTPS| G[API Gateway / WAF]
  end

  G --> L[Load Balancer]

  subgraph Compute[Application Tier • Multi-AZ • Auto Scaling]
    L --> A[Application Servers / API Pods]
  end

  A -->|Cache hot reads| R[(Redis Cache)]
  A -->|Read/Write| D[(Primary Database)]
  A -->|Publish tasks| Q[(Message Queue)]

  subgraph Async[Background Processing]
    Q --> W[Workers]
    W -->|Finalize orders/payments| D
    W -->|Update/Invalidate| R
  end
```

---

## 2. Redis Caching Strategy

**Goals**:
- Reduce database load.
- Prevent overselling of tickets.
- Keep read operations under 200ms.

**What to Cache**:
- **Event lists & details**: Stored as JSON with TTL 5–15 minutes.
- **Top 5 events by sales**: Small dataset, TTL 1–2 minutes.
- **Inventory counters**: No TTL, updated atomically.
- **Temporary reservations**: TTL 2–5 minutes (auto‑release if unpaid).

**Patterns**:
- **Cache‑Aside**: Read from cache first, if missing → read from DB and store in cache.
- **Atomic Lua Scripts**: For holding or releasing tickets without race conditions.
- **Key Design**:
  - `events:list`
  - `event:{id}`
  - `inventory:{eventId}`
  - `reservation:{token}`

**Invalidation**:
- When events are updated → remove related cache entries.
- On ticket sale → update inventory counter and remove old top‑5 cache.

---
```mermaid Redis
flowchart LR
  Client --> APIGW[API Gateway]
  APIGW --> LB[Load Balancer]
  LB --> APP[Application Servers]

  APP -->|Hot reads and counters| REDIS[(Redis Cache)]
  APP -->|Persistent data| DB[(Database)]

  subgraph RedisCacheStrategy [Redis Cache Strategy]
    R1[Event list and details TTL 5-15m]
    R2[Top 5 by sales TTL 1-2m]
    R3[Inventory counters no TTL]
    R4[Temporary reservations TTL 2-5m]
  end

  REDIS --> R1
  REDIS --> R2
  REDIS --> R3
  REDIS --> R4

  APP --> MQ[(Message Queue)]
  MQ --> Worker[Background Workers]
  Worker --> DB
  Worker --> REDIS
```
**End of Document**
