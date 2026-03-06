# See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

# This stage is used when running from VS in fast mode (Default for Debug configuration)
FROM mcr.microsoft.com/dotnet/runtime:9.0 AS base
USER $APP_UID
WORKDIR /app
COPY ["Server/ServerProgram/keys/server_private_key.pem", "keys/"]
EXPOSE 8999
EXPOSE 9888
EXPOSE 5432

# This stage is used to build the service project
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Server/ServerProgram/ServerProgram.csproj", "Server/ServerProgram/"]
COPY ["Utils/Network/Network.csproj", "Utils/Network/"]
COPY ["Utils/Crypto/Crypto.csproj", "Utils/Crypto/"]
COPY ["Utils/Protocol/Protocol.csproj", "Utils/Protocol/"]
COPY ["Utils/Serialize-Protobuf-Management/Serialize-Protobuf-Management.csproj", "Utils/Serialize-Protobuf-Management/"]
COPY ["Utils/Serialize-Protobuf/Serialize-Protobuf.csproj", "Utils/Serialize-Protobuf/"]
COPY ["Server/Database/PostgresUsage/PostgresUsageClass.csproj", "Server/Database/PostgresUsage/"]
COPY ["Server/lib/HandleCommandProtoBufMSG/HandleCommandProtoBufMSG.csproj", "Server/lib/HandleCommandProtoBufMSG/"]
RUN dotnet restore "./Server/ServerProgram/ServerProgram.csproj"
COPY . .
WORKDIR "/src/Server/ServerProgram"
RUN dotnet build "./ServerProgram.csproj" -c $BUILD_CONFIGURATION -o /app/build

# This stage is used to publish the service project to be copied to the final stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./ServerProgram.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# This stage is used in production or when running from VS in regular mode (Default when not using the Debug configuration)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ServerProgram.dll"]