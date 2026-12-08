# Android APK build — final setup

The repository is prepared for a Unity 6 Android build. GitHub Actions cannot legally activate Unity without a license supplied by the repository owner.

## One-time owner action
1. Create or use a Unity account and obtain the Unity Personal license activation file for the build runner, following the GameCI Unity license instructions.
2. In this GitHub repository, open **Settings → Secrets and variables → Actions → New repository secret**.
3. Add a secret named **UNITY_LICENSE** and paste the complete license contents.
4. Open **Actions → Build SHAMLY FC Android APK → Run workflow**.
5. When the run finishes, open its summary and download the **SHAMLY-FC-2027-APK** artifact.

## What the first build contains
The first APK is a playable prototype foundation: a placeholder football pitch, controllable player capsule, ball physics, touch joystick, shoot/pass/sprint buttons, follow camera, and career attribute/training/save code.

It is not yet the complete high-fidelity career game. Authentic club rosters, licensed kits/logos, full leagues and competition schedules, advanced player animations, stadium art, commentary, contracts/transfers UI, and final visual polish are later production tasks. Do not distribute licensed third-party assets without permission.
