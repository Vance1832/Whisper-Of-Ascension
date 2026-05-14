# Whisper Of Ascension

Third-person, single-level mystery/collectible game set in a haunted cemetery. You play a lost ghost guided by three ancient spirit trees. Recover memory shards, then answer a short “case” quiz to ascend.

## Quick Pitch
- **Genre:** Exploration + Collectible + Light deduction/quiz
- **Setting:** Halloween cemetery (spooky, stylized)
- **Goal:** Collect skull “memory shards” to unlock clues and correctly identify:
  1. Who you were (Identity)
  2. How you died (Death)
  3. How you ascend (Ritual)

## Core Loop
1. Follow the **Guide** objective text to a glowing spirit-tree trigger.
2. Watch short **Tree** dialogue.
3. Collect 3 memory shards for the current stage (Identity → Death → Ritual).
4. Return to the stage’s spirit tree.
5. Answer the multiple-choice quiz.
6. On final correct answer: win (ascend). Any wrong answer: lose.

## Controls
- **Move:** `WASD`
- **Camera:** Mouse (third-person follow)
- **Pause:** UI `Pause` button (top-left)

## Unity Version / Rendering
- Built with **Unity 6**.
- Recommended render pipeline: **URP** (assets/shaders use Shader Graph).

## Project Structure (Important Folders)
- `Assets/Scenes` – Main scene(s)
- `Assets/Scripts/Gameplay` – collectibles, case system, story UI, quiz system
- `Assets/Scripts/Player` – ghost movement/animation controller
- `Assets/Scripts/Camera` – third-person camera logic (if enabled)
- `Assets/Scripts/VFX` – small VFX helpers (e.g., bobbing)

## How To Open & Play
1. Open the project folder in Unity Hub.
2. Open the main scene (e.g. `Assets/Scenes/MainScene`).
3. Press Play.

## Build
1. `File` → `Build Profiles…` (Unity 6) or Build Settings depending on editor.
2. Add the main scene to the build scene list.
3. Choose a target platform (Mac/Windows).
4. Build.

## Gameplay Systems (High-Level)
- **Story/UI channels:** Separate TMP text channels for Ghost / Tree / Hint / Guide.
- **Collectibles:** Spawned per stage; each pickup triggers VFX/SFX and reveals a clue.
- **Case system:** Randomized “case” pulled from pools (Identity/Death/Ritual).
- **Quiz:** Multiple-choice questions per stage; correct advances, wrong ends run.
- **Pause/Win/Lose:** UI panels; guide text clears on end states.

## Credits / Assets
This project uses free/third-party Unity Asset Store content (character, cemetery environment, VFX/SFX packs). See asset folders under `Assets/` for included packages and license/readme files.

## Notes
- This is a student/portfolio project. The code favors clarity over heavy optimization.
- If something looks pink/magenta in-editor, it is usually a shader/pipeline mismatch; verify URP + Shader Graph is installed and materials are upgraded/assigned correctly.

