# 📁 Folder Management Plugin for Jellyfin

A lightweight, native Jellyfin plugin that automatically creates, syncs, and cleans up standalone libraries for every immediate subfolder inside a configured parent directory—eliminating manual library setup for large media collections.

---

## ✨ Features

- **⚡ Auto-Sync & Real-Time File Watcher:** Automatically creates standalone libraries when you click **Save** and actively watches your parent directory for newly created or deleted subfolders.
- **🧹 Automatic Deletion Cleanup:** Removes Jellyfin libraries automatically when their corresponding subfolder is deleted from disk.
- **🗑️ One-Click Bulk Remove:** Cleanly remove all plugin-managed subfolder libraries at once directly from the plugin settings page without touching your actual media files.
- **🎬 Configurable Content Types:** Assign **Home Videos & Photos**, **Movies**, **Shows**, or **Music** to newly generated libraries.
- **⏱️ Scheduled Task Support:** Trigger a manual sync anytime or configure custom intervals via **Dashboard > Scheduled Tasks**.

---

## 🚀 Installation

### Option 1: Via Jellyfin Plugin Repository (Recommended)

1. Open your Jellyfin web interface and navigate to **Dashboard > Plugins > Repositories**.
2. Click the **`+`** button to add a new repository:
   - **Repository Name:** `Sairam's Jellyfin Plugins` *(or any name you prefer)*
   - **Repository URL:**
     ```text
     [https://raw.githubusercontent.com/SairamAlamuri/jellyfin-folder-management/main/manifest.json](https://raw.githubusercontent.com/SairamAlamuri/jellyfin-folder-management/main/manifest.json)
     ```
3. Click **Save**, then switch to the **Catalog** tab at the top.
4. Locate **Folder Management**, click **Install**, and **Restart** Jellyfin when prompted.

### Option 2: Manual Installation

1. Download the latest release `.zip` from the [Releases](https://github.com/SairamAlamuri/jellyfin-folder-management/releases) page.
2. Extract the contents into a `FolderManagement` folder inside your Jellyfin server's `plugins` directory:
   - **Windows:** `C:\ProgramData\Jellyfin\Server\plugins\FolderManagement\`
   - **Linux:** `/var/lib/jellyfin/plugins/FolderManagement/`
   - **Docker:** `/config/plugins/FolderManagement/`
3. Restart your Jellyfin server.

---

## ⚙️ Configuration & Usage

1. Navigate to **Dashboard > Plugins > Folder Management**.
2. Enter your **Parent Folder Path** (the directory containing the subfolders you want turned into separate libraries, e.g., `E:\Media\Collections`).
3. Select the default **Library Content Type** (`Home Videos & Photos`, `Movies`, `Shows`, or `Music`).
4. Check **Enable Auto Sync**
