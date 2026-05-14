# Whisper Of Ascension — Game Design Document (GDD)

## 1. High Concept
**Whisper Of Ascension** is a short, replayable third-person exploration game set in a haunted cemetery. You play a memory-lost ghost guided by spirit trees. Each run generates a hidden “case” (Identity, Death, Ritual). Collect memory shards to uncover clues, then answer a quiz to ascend.

## 2. Goals
- Deliver a complete, playable level with clear start-to-finish structure.
- Create strong Halloween cemetery atmosphere with lighting, fog, VFX, and audio.
- Make the core loop simple to understand: **Talk → Collect → Return → Answer**.
- Add replayability via randomized “case” selection.

## 3. Target Audience
- Players who enjoy short atmospheric exploration games.
- Casual puzzle/quiz players.
- Students/portfolio viewers evaluating design + implementation fundamentals.

## 4. Pillars
- **Readable objectives:** Always know what to do next (persistent Guide text).
- **Atmosphere first:** Spooky lighting, fog, and soundscape.
- **Small mysteries:** Clues feel meaningful; the quiz is short and satisfying.
- **Juice:** Pickups feel rewarding (VFX + SFX + glow + motion).

## 5. Player Fantasy
“I’m a lost spirit piecing together my story, guided by something ancient, until I finally escape.”

## 6. Core Loop
1. **Ghost Intro**: brief inner monologue (GhostText typing effect).
2. **Identity Tree**: approach the lit trigger; spirit speaks (TreeText).
3. **Collect Identity Shards**: 3 skull shards reveal hints (HintText).
4. **Return & Answer**: quiz (multiple-choice).
5. Repeat for **Death** and **Ritual** stages.
6. Final correct answer: **Ascend / Win**. Wrong answer at any quiz: **Lose**.

## 7. Narrative Summary
The ghost awakens in a cemetery with no memory. Three spirit trees offer guidance, but only in fragments. As the ghost recovers identity, death, and the ascension ritual, the truth becomes clear: memory itself is the key to release.

### Spirit Tree Dialogue (Stage Intros)
**Tree 1 — Identity**
1. Little ghost… you drift without a name.
2. To ascend, you must remember who you once were.
3. Fragments of your past lie within scattered skulls.
4. Go—collect them, and reclaim your identity.

**Tree 2 — Death**
1. You have remembered who you were… but not how you fell.
2. Your death binds you to this place.
3. The skulls now hold the truth of your final moments.
4. Find them, and uncover how your life ended.

**Tree 3 — Ritual**
1. You know your past… and your death.
2. But ascension requires more than memory.
3. The final fragments reveal the path beyond this world.
4. Gather them, and discover how to ascend.

## 8. Mechanics

### 8.1 Movement (Ghost)
- Third-person movement using a Character Controller.
- Ghost rotates to movement direction; tuned acceleration/deceleration for “floaty” feel.

### 8.2 Collectibles (Memory Shards)
- 3 collectibles per stage: Identity, Death, Ritual.
- Pickup triggers:
  - Instant destroy/disable of collectible object.
  - Pickup VFX and SFX.
  - Hint displayed (HintText).
  - Objective text updates (GuideText).

### 8.3 Case System (Replayability)
- A run randomly chooses:
  - **Identity** from Identity Pool
  - **Death** from Death Pool
  - **Ritual** from Ritual Pool
- Hints reveal information stage-by-stage.
- Quiz options include the correct answer plus decoys.

### 8.4 Quiz System
- Triggered by returning to the active stage’s spirit tree.
- Player chooses 1 option from multiple choices.
- Wrong answer: Lose state.
- Correct answer:
  - Advances to next stage (Identity → Death → Ritual).
  - On final stage, triggers Win state.

### 8.5 UI
**Text channels**
- GhostText: internal monologue (typing animation).
- TreeText: spirit-tree dialogue.
- HintText: collectible clue lines.
- GuideText: persistent objective (“Find guide”, “Collect shards”, “Return”, “Find next”).

**Panels**
- Pause Panel: Resume, Exit.
- Win Panel: Next/Exit (or Play Again).
- Lose Panel: Restart/Exit.

## 9. Level Design

### 9.1 Level: Cemetery (Single Level)
- Stylized cemetery with fences, trees, props, and focal points.
- Three spirit trees placed in distinct zones to support stage progression.
- Collectibles are spread to encourage exploration but remain findable within short playtime.

### 9.2 Guidance
- Only one tree trigger is relevant at a time (identity → death → ritual).
- GuideText always points to the next required action.
- Strong visual beacon: tree light VFX + emissive glow.

## 10. Art Direction
- Halloween cemetery vibe: warm lanterns + cold moonlight contrast.
- Fog/volume for depth and mood.
- Collectibles stand out with:
  - emissive/glow
  - idle aura VFX
  - gentle bob + skull rotation

## 11. Audio Direction
- Ambient spooky loop (background music).
- Pickup SFX: short, bright “memory” cue.
- UI SFX (optional): click/confirm sounds.
- Music stops on Win/Lose.

## 12. VFX Direction
- Spirit tree beacon: soft glow with subtle particles.
- Collectible idle aura: runic circle / mist / sparkle.
- Pickup burst: quick impact + particles (stage-colored variants optional).

## 13. Difficulty & Tuning
- Collectibles per stage: 3 (tunable).
- Quiz choices per question: 3 (tunable).
- Movement: moderate speed with smooth turning (tunable).

## 14. Technical Summary (Unity)
- Unity 6, URP, Shader Graph.
- Key scripts (high level):
  - `Assets/Scripts/Gameplay/QuizManager.cs`
  - `Assets/Scripts/Gameplay/CaseManager.cs`
  - `Assets/Scripts/Gameplay/CasePool.cs`
  - `Assets/Scripts/Gameplay/Collectible.cs`
  - `Assets/Scripts/Gameplay/SpiritGuideTrigger.cs`
  - `Assets/Scripts/Gameplay/StoryUI.cs`
  - `Assets/Scripts/Gameplay/GameUIManager.cs`

## 15. Known Risks / Future Polish
- Add a short fade/transition on win (ascend visual).
- Add subtle camera shake on pickup.
- Add accessibility toggles: typing speed, subtitles size, volume sliders.
- Add main menu + level select if expanding beyond a single level.

## 16. Deliverables
- Playable Unity project with one complete level and replayable case system.
- README for GitHub.
- GDD (this document) for coursework/portfolio.

