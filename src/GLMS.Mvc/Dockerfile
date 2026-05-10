FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["src/GLMS.Mvc/GLMS.Mvc.csproj", "src/GLMS.Mvc/"]
COPY ["src/GLMS.Domain/GLMS.Domain.csproj", "src/GLMS.Domain/"]
RUN dotnet restore "src/GLMS.Mvc/GLMS.Mvc.csproj"
COPY . .
WORKDIR "/src/src/GLMS.Mvc"
RUN dotnet publish "GLMS.Mvc.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "GLMS.Mvc.dll"]
