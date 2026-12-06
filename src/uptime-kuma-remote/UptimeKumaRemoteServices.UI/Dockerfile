# Build stage: compile the SPA.
FROM node:22-alpine AS build
WORKDIR /src
COPY ["UptimeKumaRemoteServices.UI/package.json", "UptimeKumaRemoteServices.UI/package-lock.json", "UptimeKumaRemoteServices.UI/"]
WORKDIR /src/UptimeKumaRemoteServices.UI
RUN npm ci
WORKDIR /src
COPY UptimeKumaRemoteServices.UI/ UptimeKumaRemoteServices.UI/
WORKDIR /src/UptimeKumaRemoteServices.UI
RUN npm run build

# Final stage: serve the built static files, proxying /api to the backend service.
FROM nginx:1.27-alpine AS final
COPY UptimeKumaRemoteServices.UI/nginx.conf /etc/nginx/conf.d/default.conf
COPY --from=build /src/UptimeKumaRemoteServices.UI/dist /usr/share/nginx/html
EXPOSE 80
