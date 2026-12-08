# Android APK build — final setup

The Unity 6 project and GitHub Actions build workflow are prepared. The remaining blocker is Unity licensing: GitHub's build runner must be activated with the project owner's Unity license. Never send your Unity password or license file to ChatGPT.

## One-time license setup (Unity Personal)
1. On a computer with Unity Hub, sign in to your Unity account.
2. In Unity Hub, open Preferences/Settings → Licenses → Add → Get a free Personal license. Complete activation so Unity creates the `.ulf` license file.
3. In this GitHub repository, open **Settings → Secrets and variables → Actions**.
4. Add these three repository secrets:
   - `UNITY_LICENSE`: the complete contents of the `.ulf` license file.
   - `UNITY_EMAIL`: your Unity account email.
   - `UNITY_PASSWORD`: your Unity account password.
5. Open **Actions → Build SHAMLY FC Android APK → Run workflow**.
6. When the run finishes successfully, open its summary and download the **SHAMLY-FC-2027-APK** artifact.

GameCI's current Personal-license guidance requires a license activated through Unity Hub and the Unity account credentials as GitHub secrets. Do not paste credentials into a chat or commit them into the repository.

## What the first build contains
The first APK is a playable prototype foundation: a placeholder football pitch, controllable player capsule, ball physics, touch joystick, shoot/pass/sprint buttons, follow camera, and career attribute/training/save code.

It is not yet the complete high-fidelity career game. Authentic club rosters, licensed kits/logos, full leagues and competition schedules, advanced player animations, stadium art, commentary, contracts/transfers UI, and final visual polish are later production tasks. Do not distribute licensed third-party assets without permission.
