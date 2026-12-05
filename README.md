# 📁 Subfolder Library Sync for Jellyfin

![Jellyfin](https://shields.io)
![.NET](https://shields.io)
![GitHub Release](https://shields.io)

A lightweight Jellyfin plugin that automatically scans a parent directory and registers every immediate subfolder as its own standalone library—keeping separate folders displayed individually instead of merging them into a single library.

---

## ✨ Features

- **Automatic Subfolder Discovery:** Scans a configured parent folder and creates a dedicated Jellyfin library for each immediate subfolder.
- **Duplicate Safe:** Skips folders that already exist as libraries in Jellyfin (case-insensitive).
- **Configurable Content Type:** Assign `Home Videos & Photos`, `Movies`, `Shows`, or `Music` to newly created libraries.
- **Native Scheduled Task:** Runs on demand or on a custom schedule directly inside **Dashboard > Scheduled Tasks**—no external scripts or API keys required.

---

## 🚀 Installation (via Jellyfin Plugin Repository)

1. Open your **Jellyfin Dashboard** and go to **Plugins > Repositories**.
2. Click **`+` (Add Repository)** and enter:
   - **Repository Name:** `Subfolder Library Sync`
   - **Repository URL:**
     ```text
     https://https://githubusercontent.comSairamAlamuri/jellyfin-subfolder-library-sync/main/manifest.json
     ```
3. Switch to the **Available** tab, search for **Subfolder Library Sync**, and click **Install**.
4. **Restart** your Jellyfin server to activate the plugin.

---

## ⚙️ Configuration & Usage

1. Navigate to **Dashboard > Plugins > Installed > Subfolder Library Sync**.
2. Set your **Parent Folder Path** (for example, `D:\Media\Subfolders`) and choose your preferred **Library Content Type**.
3. Click **Save**.
4. Go to **Dashboard > Scheduled Tasks**, locate **Sync Subfolders as Separate Libraries** under the **Library** category, and click **Play (`▶`)** (or add an automatic trigger).

---

## 🛠️ Building from Source

### Prerequisites
- [.NET 8.0 SDK](https://microsoft.com)

### Compile
```bash
dotnet publish -c Release
```
Copy `bin/Release/net8.0/publish/SubfolderLibrarySync.dll` into your Jellyfin `plugins/SubfolderLibrarySync/` directory and restart the server.

---

## 📄 License

This project is open source and available under the [MIT License](LICENSE).
