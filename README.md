---
title: FreeAIHub
emoji: ✨
colorFrom: indigo
colorTo: purple
sdk: docker
app_port: 7860
pinned: false
---

# FreeAIHub – ASP.NET Core MVC AI Creative Platform

> **Create. Imagine. Generate. All with AI.**

FreeAIHub is an ASP.NET Core MVC (.NET 10 LTS) web application offering:
- **AI Script Writer** (`/ai-script-writer`) — Scene-by-scene scripts in English, Urdu, Roman Urdu, Arabic, Hindi, and more, with TXT & PDF export.
- **AI Image Generator** (`/ai-image-generator`) — Text-to-image studio with styles, aspect ratios, and downloads.
- **AI Video Generator & Storyboard Video Maker** (`/ai-video-generator`) — Async Pollinations video job polling plus a browser-side Storyboard Video Maker fallback.
- **12 Specialized AI Tools** (`/ai-tools`) — YouTube titles/descriptions/outlines, Instagram captions, hashtags, emails, resumes, cover letters, stories, prompt enhancers, and blog outlines.

## Environment Variables (Hugging Face Space Settings)
Add your Pollinations API key as a **Secret** in your Space Settings:
- `Pollinations__ApiKey`: Your key from `https://enter.pollinations.ai`
- `Site__BaseUrl`: Your Space URL (e.g., `https://huggingface.co/spaces/<username>/FreeAIHub` or `https://<username>-freeaihub.hf.space`)
