FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["WebhookApi/WebhookApi.csproj", "WebhookApi/"]
RUN dotnet restore "WebhookApi/WebhookApi.csproj"
COPY . .
WORKDIR "/src/WebhookApi"
RUN dotnet publish "WebhookApi.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "WebhookApi.dll"]
