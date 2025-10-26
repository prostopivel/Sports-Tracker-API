FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["src/FitnessTracker.API/FitnessTracker.API.csproj", "src/FitnessTracker.API/"]
COPY ["src/FitnessTracker.Application/FitnessTracker.Application.csproj", "src/FitnessTracker.Application/"]
COPY ["src/FitnessTracker.Core/FitnessTracker.Core.csproj", "src/FitnessTracker.Core/"]
COPY ["src/FitnessTracker.Infrastructure/FitnessTracker.Infrastructure.csproj", "src/FitnessTracker.Infrastructure/"]
COPY ["src/FitnessTracker.Shared/FitnessTracker.Shared.csproj", "src/FitnessTracker.Shared/"]

RUN dotnet restore "src/FitnessTracker.API/FitnessTracker.API.csproj"

COPY . .
WORKDIR "/src/src/FitnessTracker.API"
RUN dotnet publish "FitnessTracker.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "FitnessTracker.API.dll"]