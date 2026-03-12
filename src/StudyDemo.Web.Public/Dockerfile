#See https://aka.ms/containerfastmode to understand how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:7.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:7.0 AS build
WORKDIR /src
COPY ["src/StudyDemo.Web.Public/StudyDemo.Web.Public.csproj", "src/StudyDemo.Web.Public/"]
COPY ["src/StudyDemo.Web.Core/StudyDemo.Web.Core.csproj", "src/StudyDemo.Web.Core/"]
COPY ["src/StudyDemo.Application/StudyDemo.Application.csproj", "src/StudyDemo.Application/"]
COPY ["src/StudyDemo.Application.Shared/StudyDemo.Application.Shared.csproj", "src/StudyDemo.Application.Shared/"]
COPY ["src/StudyDemo.Core.Shared/StudyDemo.Core.Shared.csproj", "src/StudyDemo.Core.Shared/"]
COPY ["src/StudyDemo.Core/StudyDemo.Core.csproj", "src/StudyDemo.Core/"]
COPY ["src/StudyDemo.EntityFrameworkCore/StudyDemo.EntityFrameworkCore.csproj", "src/StudyDemo.EntityFrameworkCore/"]
COPY ["src/StudyDemo.GraphQL/StudyDemo.GraphQL.csproj", "src/StudyDemo.GraphQL/"]
RUN dotnet restore "src/StudyDemo.Web.Public/StudyDemo.Web.Public.csproj"
COPY . .
WORKDIR "/src/src/StudyDemo.Web.Public"
RUN dotnet build "StudyDemo.Web.Public.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "StudyDemo.Web.Public.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "StudyDemo.Web.Public.dll"]
