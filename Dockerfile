# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY Setis.Users.sln ./
COPY src/Setis.Users.Domain/Setis.Users.Domain.csproj src/Setis.Users.Domain/
COPY src/Setis.Users.Application/Setis.Users.Application.csproj src/Setis.Users.Application/
COPY src/Setis.Users.Infrastructure/Setis.Users.Infrastructure.csproj src/Setis.Users.Infrastructure/
COPY src/Setis.Users.Api/Setis.Users.Api.csproj src/Setis.Users.Api/

RUN dotnet restore src/Setis.Users.Api/Setis.Users.Api.csproj

COPY . .
RUN dotnet publish src/Setis.Users.Api/Setis.Users.Api.csproj -c Release -o /app/publish --no-restore

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:5000
ENV ASPNETCORE_ENVIRONMENT=Development

COPY --from=build /app/publish .

EXPOSE 5000

ENTRYPOINT ["dotnet", "Setis.Users.Api.dll"]
