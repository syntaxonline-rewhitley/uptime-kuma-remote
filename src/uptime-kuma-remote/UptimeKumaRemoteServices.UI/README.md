This is a frontend end application to manage services in the Api. Application is built on React UX managed by UI routes

## Stack

React + TypeScript, built with Vite, routed with react-router-dom.

## Getting started

```
npm install
npm run dev
```

The dev server proxies `/api/*` to the backend at `http://localhost:5234` (see `vite.config.ts`), so run the `UptimeKumaRemoteServices` API alongside it. To point at a different API base URL instead, copy `.env.example` to `.env` and set `VITE_API_BASE_URL`.

```
npm run build   # type-check + production build
npm run lint     # oxlint
```
