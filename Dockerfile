# syntax=docker/dockerfile:1
# Template consumer image. Build context: the repository root.
#   docker build --secret id=github_token,env=GITHUB_TOKEN -t gamerscommunity/template-consumer .
# The token (read:packages) restores GamersCommunity.Core from GitHub Packages; as a secret it never lands in a layer.
# compose.yml passes it as the GITHUB_TOKEN build argument instead, which Podman builds accept everywhere.

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG GITHUB_TOKEN=
WORKDIR /src

COPY nuget.config Directory.Build.props stylecop.json .editorconfig ./
COPY Template.Consumer/Template.Consumer.csproj Template.Consumer/
COPY Template.Database/Template.Database.csproj Template.Database/
RUN --mount=type=secret,id=github_token,env=GITHUB_TOKEN_SECRET \
    TOKEN="${GITHUB_TOKEN_SECRET:-$GITHUB_TOKEN}"; \
    if [ -n "$TOKEN" ]; then \
      dotnet nuget update source github --configfile nuget.config \
        --username x-access-token --password "$TOKEN" --store-password-in-clear-text; \
    fi \
    && dotnet restore Template.Consumer/Template.Consumer.csproj \
    && rm -f nuget.config

COPY Template.Consumer/ Template.Consumer/
COPY Template.Database/ Template.Database/
RUN dotnet publish Template.Consumer/Template.Consumer.csproj -c Release -o /app/publish --no-restore /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
ARG VERSION=
LABEL org.opencontainers.image.title="gamerscommunity-template-consumer" org.opencontainers.image.version="${VERSION}"
ENV APP_VERSION="${VERSION}" \
    DOTNET_ENVIRONMENT=Docker
WORKDIR /app
RUN chown app:app /app
COPY --from=build --chown=app:app /app/publish .
USER app
ENTRYPOINT ["dotnet", "Template.Consumer.dll"]
