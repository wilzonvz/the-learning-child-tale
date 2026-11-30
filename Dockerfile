FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY ["TheLearningChildTale.RazorPages.csproj", "./"]
RUN dotnet restore "TheLearningChildTale.RazorPages.csproj"

COPY . .
RUN dotnet publish "TheLearningChildTale.RazorPages.csproj" -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:9.0
WORKDIR /app

# Render inyecta PORT; si no existe, ASP.NET Core usa 8080.
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "TheLearningChildTale.RazorPages.dll"]
