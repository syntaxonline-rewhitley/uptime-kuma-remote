// Same-origin by default so it rides the dev-server/nginx proxy (see vite.config.ts /
// nginx.conf), exactly like src/api/client.ts does for /api. Override only if the UI is served
// from somewhere that can't proxy to the API.
const HUB_BASE_URL = import.meta.env.VITE_HUB_BASE_URL ?? ''

export const DASHBOARD_HUB_URL = `${HUB_BASE_URL}/hubs/dashboard`
