FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["src/GLMS.Api/GLMS.Api.csproj", "src/GLMS.Api/"]
COPY ["src/GLMS.Domain/GLMS.Domain.csproj", "src/GLMS.Domain/"]
RUN dotnet restore "src/GLMS.Api/GLMS.Api.csproj"
COPY . .
WORKDIR "/src/src/GLMS.Api"
RUN dotnet publish "GLMS.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
RUN mkdir -p /app/wwwroot/uploads/contracts
ENTRYPOINT ["dotnet", "GLMS.Api.dll"]
