# DocMind: Secure Document Q&A with RAG, Streaming and MCP (.NET)

A production-minded AI backend in .NET: upload documents, ask questions, get streamed answers with citations. Includes an MCP server so AI assistants can use it as a tool, plus an evaluation harness and guardrails.

> Status: work in progress. Milestones are tracked below.

## What it does
1. Ingests documents (PDF, Markdown), splits them into chunks and stores embeddings in a vector database.
2. Answers questions with retrieval-augmented generation (RAG) and returns citations.
3. Streams answers token by token using Server-Sent Events.
4. Exposes search and ask as tools through an MCP server.
5. Protects the system with per-tenant access control, prompt-injection checks, rate limits and a response cache.
6. Measures quality with an evaluation set and tracks tokens, latency and cost.

## Architecture
```
Client / AI assistant (MCP)
        |
   DocMind.Api (ASP.NET Core minimal API, SSE streaming)
        |-- Ingestion: chunk -> embed -> vector store (Qdrant)
        |-- Retrieval: hybrid search + rerank
        |-- Generation: LLM via Microsoft.Extensions.AI
        |-- Guardrails, cache (Redis), rate limiting
        |-- Telemetry: OpenTelemetry traces, token and cost metrics
```

## Tech
C#, .NET, ASP.NET Core, Microsoft.Extensions.AI, Microsoft.Extensions.VectorData, Qdrant, Redis, MCP (Model Context Protocol), OpenTelemetry, Docker, Kubernetes, CI/CD.

## Getting started
**Prerequisites:** [.NET 8 SDK](https://dotnet.microsoft.com/download), [Docker Desktop](https://www.docker.com/products/docker-desktop/), Git.

1. Clone the repo
```
git clone https://github.com/MaheshGuttedar/docmind-rag-dotnet.git
cd docmind-rag-dotnet
```
2. Start Qdrant and Redis
```
docker compose up -d
```
3. Run the API
```
dotnet run
```
4. Check it is up (use the port shown in the console)
```
curl http://localhost:5000/health
```

## Where to start building
Work through the milestones in order. Start with milestone 1: add chunking and embeddings in an `Ingestion` folder and store the vectors in Qdrant.

## Milestones
- [ ] 1. Document ingestion: chunking, embeddings, vector store
- [ ] 2. RAG question answering with citations
- [ ] 3. Streaming answers over SSE
- [ ] 4. MCP server exposing `search_documents` and `ask_question` tools
- [ ] 5. Guardrails: tenant isolation, prompt-injection checks, rate limiting, caching
- [ ] 6. Observability: OpenTelemetry traces, token and cost tracking
- [ ] 7. Evaluation set (30-50 questions) with retrieval and answer-quality scores in `docs/`
- [ ] 8. Docker image, Kubernetes manifests, CI/CD pipeline

## Design decisions
Add here: chunk size and overlap, why this embedding model, how citations are built, how tenant isolation works, cost and latency per question.

## Data
Only public or self-written sample documents. No client data or code.
