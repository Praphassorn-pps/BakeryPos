# Dockerfile สำหรับ ASP.NET Core Web API
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 5000

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY . .
RUN dotnet restore ./BakeryPOS.Api/BakeryPOS.Api.csproj
RUN dotnet publish ./BakeryPOS.Api/BakeryPOS.Api.csproj -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "BakeryPOS.Api.dll"]
