# ─────────────────────────────────────────────────────────────────────────────
# Little Brother — Server Dockerfile
#
# Build context must be the REPOSITORY ROOT (the folder that contains Agent/,
# Client/, Server/, Utils/, etc.).
#
#   docker build -t little-brother-server .
#   docker compose up
# ─────────────────────────────────────────────────────────────────────────────

# ── Stage 1: Build ────────────────────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy only the .csproj files first — Docker caches the restore layer as long
# as no project files change, which is the fast path in CI.
COPY ["Server/ServerProgram/ServerProgram.csproj",                           "Server/ServerProgram/"]
COPY ["Server/Database/PostgresUsage/PostgresUsageClass.csproj",             "Server/Database/PostgresUsage/"]
COPY ["Server/lib/HandleCommandProtoBufMSG/HandleCommandProtoBufMSG.csproj", "Server/lib/HandleCommandProtoBufMSG/"]
COPY ["Utils/Network/Network.csproj",                                        "Utils/Network/"]
COPY ["Utils/Crypto/Crypto.csproj",                                          "Utils/Crypto/"]
COPY ["Utils/Protocol/Protocol.csproj",                                      "Utils/Protocol/"]
COPY ["Utils/AppConfig/ServerConfig.csproj",                                 "Utils/AppConfig/"]
COPY ["Utils/Serialize-Protobuf-Management/Serialize-Protobuf-Management.csproj", "Utils/Serialize-Protobuf-Management/"]
COPY ["Utils/Serialize-Protobuf/Serialize-Protobuf.csproj",                  "Utils/Serialize-Protobuf/"]

RUN dotnet restore "Server/ServerProgram/ServerProgram.csproj"

# Now copy the full source and publish
COPY . .
WORKDIR /src/Server/ServerProgram
RUN dotnet publish "ServerProgram.csproj" \
      -c Release \
      -o /app/publish \
      /p:UseAppHost=false

# ── Stage 2: Runtime ──────────────────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/runtime:9.0 AS final
WORKDIR /app

# Copy the published output
COPY --from=build /app/publish .

# Runtime directories (bind-mounted in docker-compose; pre-create so the app
# can start even if the operator hasn't populated them yet).
RUN mkdir -p keys Versions client_updates

# Ports exposed by the server:
#   8999  — agent connections
#   7778  — parent-client connections
#   8989  — installer connections
#   9888  — admin panel connections
EXPOSE 8999
EXPOSE 7778
EXPOSE 8989
EXPOSE 9888

# All configuration is injected via environment variables — see .env.example.
ENTRYPOINT ["dotnet", "ServerProgram.dll"]