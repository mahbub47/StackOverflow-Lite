# --- STAGE 1: Build & Publish ---
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build-env
WORKDIR /src

# 1. Copy the entire Src folder structure first so all relative project references are valid
COPY Src/ ./Src/

# 2. Run restore directly on the Host project 
# (Since the whole Src folder is there, it will successfully find Domain, Application, etc.)
RUN dotnet restore "./Src/StackOverflow-Lite.Host/StackOverflow-Lite.Host.csproj"

# 3. Build and publish the application
RUN dotnet publish "./Src/StackOverflow-Lite.Host/StackOverflow-Lite.Host.csproj" -c Release -o /out

# --- STAGE 2: Runtime Image ---
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build-env /out .

EXPOSE 8080
EXPOSE 8081

# Make sure the DLL name matches your actual compiled host assembly file name
ENTRYPOINT ["dotnet", "StackOverflow-Lite.Host.dll"]