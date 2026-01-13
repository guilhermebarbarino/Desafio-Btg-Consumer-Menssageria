# ===== build =====
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY BtgOrders.Api/BtgOrders.Api.csproj BtgOrders.Api/
COPY BtgOrders.Application/BtgOrders.Application.csproj BtgOrders.Application/
COPY BtgOrders.Domain/BtgOrders.Domain.csproj BtgOrders.Domain/
COPY BtgOrders.Infrastructure/BtgOrders.Infrastructure.csproj BtgOrders.Infrastructure/

# ✅ restaura só a API (e dependências)
RUN dotnet restore BtgOrders.Api/BtgOrders.Api.csproj

COPY . .

RUN dotnet publish BtgOrders.Api/BtgOrders.Api.csproj -c Release -o /app/publish

# ===== runtime =====
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
EXPOSE 8080

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "BtgOrders.Api.dll"]
