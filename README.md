# Folder Management Plugin for Jellyfin

A native Jellyfin plugin that automatically creates and removes standalone libraries for immediate subfolders inside a configured parent directory.

## Features

- **Auto-Sync & Real-Time Watcher:** Automatically creates libraries on Save and watches the parent folder for newly created or deleted subfolders.
- **Remove Deleted Subfolder Libraries:** Automatically cleans up Jellyfin libraries when their subfolder is deleted from disk.
- **One-Click Bulk Remove:** Remove all managed subfolder libraries at once from the plugin settings page without touching your media files.
- **Configurable Content Type:** Assign Home Videos & Photos, Movies, Shows, or Music to newly created libraries.

## Installation

1. Open **Dashboard > Plugins > Repositories** and click **+**.
2. Add the repository URL: `https://raw.githubusercontent.com/SairamAlamuri/jellyfin-subfolder-library-sync/main/manifest.json`
3. Go to **Available**, install **Folder Management**, and **Restart** Jellyfin.
4. Configure your **Parent Folder Path**, check **Enable Auto Sync**, and click **Save**.
