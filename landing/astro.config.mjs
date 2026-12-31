import { defineConfig } from "astro/config";
import { loadEnv } from "vite";

const env = loadEnv(process.env.NODE_ENV || "production", process.cwd(), "");
const host = env.VERCEL_PROJECT_PRODUCTION_URL;
const site = env.SITE_URL || (host && "https://" + host);
if (env.VERCEL_ENV === "production" && !site) throw Error("Set SITE_URL before deploying");
export default defineConfig({
  site: site || "http://127.0.0.1:4321",
  trailingSlash: "always"
});
