# Stage 1: Build the application
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy solution and project files and restore dependencies
COPY QCSupervisor.sln .
COPY src/QCSupervisor.Api/QCSupervisor.Api.csproj src/QCSupervisor.Api/
COPY src/QCSupervisor.Application/QCSupervisor.Application.csproj src/QCSupervisor.Application/
COPY src/QCSupervisor.Domain/QCSupervisor.Domain.csproj src/QCSupervisor.Domain/
COPY src/QCSupervisor.Infrastructure/QCSupervisor.Infrastructure.csproj src/QCSupervisor.Infrastructure/
RUN dotnet restore QCSupervisor.sln

# Copy the rest of the source code and build the application
COPY . .
WORKDIR /src/src/QCSupervisor.Api
RUN dotnet publish -c Release -o /app/publish

# Stage 2: Create the runtime image
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "QCSupervisor.Api.dll"]
