# INSTALLER Updater

INSTALLER Updater was a utility designed to update **INSTALLER** using OTA (Over-The-Air) update packages.  
It relied on an external program to connect to MEGA cloud storage, scanning folders and subfolders to determine if newer versions were available.

## Features

- **OTA Update Management:** Update INSTALLER from one version to another using official OTA packages.
- **MEGA Integration:** Uses an external tool to connect to MEGA and browse for update files.
- **Folder-Based Detection:** Checks for the presence of specific folders/subfolders to identify available updates.
- **Sequential or Single Update Mode:**  
  - **Sequential Mode:** Automatically continues updating until the latest version is reached.  
  - **Single Update Mode:** Stops after installing the first available update.

## How It Worked

1. The program connected to MEGA via an external application.
2. It scanned the update directory structure for matching OTA packages.
3. Based on user settings, it either:
   - Installed all available updates in sequence.
   - Installed only the first detected update.
4. Updated INSTALLER to the new version.

## Requirements (at the time)

- Windows operating system.
- External program capable of accessing MEGA (pre-configured).
- OTA update packages for INSTALLER.

## Status

No longer in active use due to changes in hosting and update distribution methods.

## License

Provided for archival and historical purposes.
