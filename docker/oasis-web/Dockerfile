# escape=`
# Image d'Oasis_Web : IIS sert la publication Release, HTTPS se termine dans le conteneur.
# Construite par Construire-Image.ps1, qui prépare le contexte (publication\ et Demarrer.ps1).
ARG VARIANTE
FROM mcr.microsoft.com/dotnet/framework/aspnet:4.8.1-windowsservercore-${VARIANTE}
LABEL org.opencontainers.image.source=https://github.com/Synovora/DSO

SHELL ["powershell", "-NoProfile", "-Command", "$ErrorActionPreference = 'Stop';"]
RUN Remove-Item -Path C:\inetpub\wwwroot\* -Recurse -Force

COPY publication/ C:/inetpub/wwwroot/
COPY Demarrer.ps1 C:/oasis/Demarrer.ps1

ENV FileUploadLocation=C:\oasis\upload
EXPOSE 443
ENTRYPOINT ["powershell.exe", "-NoProfile", "-ExecutionPolicy", "Bypass", "-File", "C:\\oasis\\Demarrer.ps1"]
