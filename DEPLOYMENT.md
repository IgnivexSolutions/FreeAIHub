# FreeAIHub – Deployment, API & AdSense Guide

FreeAIHub is an **ASP.NET Core MVC (.NET 10 LTS)** web application with Entity Framework Core (SQLite), Pollinations AI integration, and a browser-side Storyboard Video Maker.

---

## 1. Local Development Setup

### Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/download) (`dotnet --version` should report `10.x`)

### Run Locally
```bash
dotnet restore
dotnet build
dotnet run --urls "http://localhost:5080"
```
Then open `http://localhost:5080`.

### Database Setup (SQLite)
- `Program.cs` calls `SeedData.Initialize(db)` on startup, which runs `db.Database.EnsureCreated()` and seeds `freeaihub.db` with initial blog articles.
- **Note for free hosting:** Render's free tier filesystem is ephemeral; `freeaihub.db` resets on redeploys or instance restarts. For persistent production analytics or user accounts later, swap `UseSqlite` in `Program.cs` for PostgreSQL or another managed database using `IBlogRepository` and `IGenerationAuditRepository`.

---

## 2. Pollinations AI API & BYOP Configuration

FreeAIHub integrates with `https://gen.pollinations.ai`:
- **Model Discovery**: Queries `/text/models`, `/image/models`, `/video/models`, and `/v1/models` at runtime and caches results in `IMemoryCache`.
- **Text Generation**: `POST /v1/chat/completions`
- **Image Generation**: `GET /image/{prompt}` (with fallback to `https://image.pollinations.ai/prompt/{prompt}` when no key is set)
- **Video Generation**: Checks live `/video/models` for free-tier eligibility and runs async job polling via `/api/video/generate` and `/api/video/status/{jobId}`. When no free video model is available, users can use the built-in **Storyboard Video Maker**.

### Setting a Server API Key (Never Commit Secrets!)
Do **not** put real keys in `appsettings.json`. Set the environment variable in your host or local shell:
- `Pollinations__ApiKey=sk_your_key_here` (or `POLLINATIONS_API_KEY=sk_your_key_here`)

Users can also connect their own personal Pollinations key (**BYOP**) via the navbar key modal; it is stored only in browser `localStorage` and sent via `X-Pollinations-Key`.

---

## 3. Docker Build & Local Container Test

```bash
docker build -t freeaihub:latest .
docker run -p 10000:10000 -e Pollinations__ApiKey="sk_optional" freeaihub:latest
```
Verify health at `http://localhost:10000/health`.

---

## 4. Free Hosting Option A: Hugging Face Spaces (Docker SDK — No Credit Card Required)

1. Go to [huggingface.co/new-space](https://huggingface.co/new-space).
2. Enter a Space name (e.g., `FreeAIHub`), select **Docker** as the Space SDK, and click **Create Space**.
3. Push this repository (which already includes the Hugging Face `README.md` YAML header and port `7860` `Dockerfile`) to your Space's Git remote:
   ```bash
   git remote add hf https://huggingface.co/spaces/<your-hf-username>/FreeAIHub
   git push hf main
   ```
4. In your Space's **Settings → Variables and secrets**:
   - Add Secret: `Pollinations__ApiKey` = your `sk_...` key from `enter.pollinations.ai`
   - Add Variable: `Site__BaseUrl` = `https://<your-hf-username>-freeaihub.hf.space`
5. Hugging Face will build the Docker image and serve FreeAIHub automatically on port `7860`.

---

## 5. Free Hosting Option B: Render (Docker)

1. Push the repository to GitHub (ensure no API keys or `.db` files are committed).
2. In [Render](https://render.com/), click **New +** → **Web Service**.
3. Connect your GitHub repository.
4. Select **Runtime: Docker** and choose the **Free** instance type.
5. Set Environment Variables in Render:
   - `ASPNETCORE_ENVIRONMENT` = `Production`
   - `Site__BaseUrl` = `https://your-service-name.onrender.com`
   - `Pollinations__ApiKey` = *(optional, if you want a server-side key)*
6. Set **Health Check Path** to `/health`.
7. Deploy!

> **Important Free Tier Note:** Render free web services spin down after 15 minutes of inactivity and experience a cold start (typically 15–45 seconds) on the next request.

---

## 5. SEO & Google Search Console Setup

1. Verify `/sitemap.xml` and `/robots.txt` return HTTP 200 on your live domain.
2. Add your Render URL (or custom domain) to [Google Search Console](https://search.google.com/search-console).
3. Submit `sitemap.xml` in Search Console.

---

## 6. Google AdSense Setup Guide

Ad slots (`Views/Shared/_AdSlot.cshtml`) are **disabled by default** (`AdSense:Enabled = false`).
Once your site is live with original content and approved by Google AdSense:
1. Set `AdSense__Enabled=true` and `AdSense__PublisherId=ca-pub-xxxxxxxxxxxxxxxx` in environment variables.
2. Add the Google AdSense `<script async src="https://pagead2.googlesyndication.com/pagead/js/adsbygoogle.js?client=ca-pub-..." crossorigin="anonymous"></script>` tag to `Views/Shared/_Layout.cshtml` and initialize `(adsbygoogle = window.adsbygoogle || []).push({})`.
