#See https://aka.ms/containerfastmode to understand how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:6.0 AS base
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
WORKDIR /src
COPY ["src/StudyDemo.Migrator/StudyDemo.Migrator.csproj", "src/StudyDemo.Migrator/"]
COPY ["src/StudyDemo.EntityFrameworkCore/StudyDemo.EntityFrameworkCore.csproj", "src/StudyDemo.EntityFrameworkCore/"]
COPY ["src/StudyDemo.Core/StudyDemo.Core.csproj", "src/StudyDemo.Core/"]
COPY ["src/StudyDemo.Core.Shared/StudyDemo.Core.Shared.csproj", "src/StudyDemo.Core.Shared/"]
RUN dotnet restore "src/StudyDemo.Migrator/StudyDemo.Migrator.csproj"
COPY . .
WORKDIR "/src/src/StudyDemo.Migrator"
RUN dotnet build "StudyDemo.Migrator.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "StudyDemo.Migrator.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "StudyDemo.Migrator.dll", "-s"]
