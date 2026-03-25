FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["ConsultingCRM.API/ConsultingCRM.API.csproj", "ConsultingCRM.API/"]
COPY ["ConsultingCRM.Buisnes/ConsultingCRM.Buisnes.csproj", "ConsultingCRM.Buisnes/"]
COPY ["ConsultingCRM.Core/ConsultingCRM.Core.csproj", "ConsultingCRM.Core/"]
COPY ["ConsultingCRM.DataAccess/ConsultingCRM.DataAccess.csproj", "ConsultingCRM.DataAccess/"]
COPY ["ConsultingCRM.Infrastructure/ConsultingCRM.Infrastructure.csproj", "ConsultingCRM.Infrastructure/"]
RUN dotnet restore "./ConsultingCRM.API/ConsultingCRM.API.csproj"
COPY . .
WORKDIR "/src/ConsultingCRM.API"
RUN dotnet build "./ConsultingCRM.API.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./ConsultingCRM.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ConsultingCRM.API.dll"]