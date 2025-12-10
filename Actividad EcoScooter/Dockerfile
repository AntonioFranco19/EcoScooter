FROM mcr.microsoft.com/dotnet/runtime:8.0 AS base
USER $APP_UID
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Actividad EcoScooter/Actividad EcoScooter.csproj", "Actividad EcoScooter/"]
RUN dotnet restore "Actividad EcoScooter/Actividad EcoScooter.csproj"
COPY . .
WORKDIR "/src/Actividad EcoScooter"
RUN dotnet build "./Actividad EcoScooter.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Actividad EcoScooter.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Actividad EcoScooter.dll"]
