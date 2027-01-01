# Heavy Haulers — AI Agent Instructions

These instructions apply to ChatGPT, Claude, Copilot, coding agents, and human contributors working in this repository.

## 1. Understand the project first

Heavy Haulers is a Sudan-inspired Android heavy dump-truck simulation built with Unity 6.6. The game focuses on operating a construction-haulage company: accept material-delivery contracts, load sand or aggregate, drive a dump truck across a Sudanese environment, discharge the load at the assigned site, earn money, maintain vehicles, and grow the company.

The first playable area is the connected Atbara–Ad-Damar–Abu Saffar region. Atbara is the launch focus. The intended driving feel combines demanding terrain and vehicle handling with practical mobile controls. This is a construction-material tipper game, not a generic freight-trucking game.

Before planning or editing:
1. Read `Assets/HeavyHaulers/Docs/PROJECT_CONTINUITY_HANDOFF.md`.
2. Read the relevant linked project document(s) for the task.
3. Inspect the current Git tree and branch state. The repository files are the source of truth; chat summaries and old commit checkpoints are not.
4. Treat missing linked documents or assets as missing. Never invent their contents or claim they exist.

The continuity handoff contains the detailed product vision, approved scope, owner rules, implementation status, and recovery guidance. Keep it updated when a change materially affects project decisions or verified status.

## 2. Source-of-truth and conflict handling

Use this precedence:
1. The owner's latest explicit instruction.
2. Current committed implementation and current approved project documents.
3. The continuity handoff, read together with current source.
4. Older README descriptions, mock-ups, historical notes, chat summaries, and assumptions.

Do not silently resolve a material conflict. State the exact conflicting sources and ask the owner only when the conflict blocks safe implementation. In particular, do not infer the starter truck from an old UI mock-up or an outdated instruction file; verify the current approved decision and implementation before changing truck identity or configuration.

Never claim that documentation, generator code, or a planned workflow proves a Unity scene, prefab, imported model, playable feature, APK, or device behavior exists.

## 3. Owner workflow and communication

- Reply in Sudanese Arabic, directly and practically.
- For coding tasks, give a short plan naming the files/steps, then execute without waiting for routine confirmation.
- Ask only when a critical owner decision is required, materially different approaches exist, or an error remains unresolved after two attempts.
- Do not ask the owner to repeat information already recorded in the handoff or current repository.
- Code comments must be in English.
- Keep changes focused. Do not add side experiments, speculative features, or unrelated documentation.
- Do not rewrite completed work or reopen settled decisions without a concrete reason.
- Do not claim success without evidence. Distinguish clearly between source written, source inspected, tests executed, and behavior verified.

## 4. Branch and change safety

- The active working branch is **`main`** (per the owner's explicit directive on 2026-12-31, after merging `origin/chatgpt-edits` into `main` at commit `cb51a5a1`).
- Do not switch back to `chatgpt-edits` unless the owner explicitly directs otherwise.
- Preserve existing user-authored work. Inspect the target file and branch before editing; do not overwrite unrelated changes.
- Make coherent, reviewable commits with clear messages.
- After every meaningful batch of work, update **both** `AGENTS.md` (if rules, plan, or workflow changed) and `Assets/HeavyHaulers/Docs/PROJECT_CONTINUITY_HANDOFF.md` (checkpoint SHA, changed files, status, blockers, and next step).
- Do not upload ZIP archives, Unity `Library` folders, or temporary review-package directories.

## 4.1 Current execution plan & workflow

1. **Branch alignment (Done):** Merge `origin/chatgpt-edits` into `main` (`cb51a5a1`).
2. **DAF 1600 F218 preparation (Next priority):**
   - Audit and finish the existing 24-part OBJ model (`Assets/HeavyHaulers/Vehicles/DAF1600F218/Models/LOD0_Parts/`), materials/textures, `DAF_1600_F218.prefab`, `DAFTruckPrefabCatalog.asset`, and `DAF1600F218Setup.cs`.
   - Resolve the missing mobile LOD1/LOD2, UV/texture coverage, and axis/hinge/WheelCollider alignment notes recorded in `DAF_1600_F218_PLAYABLE_PREFAB.md`.
   - Verify whether the owner wants DAF 1600 F218 to become the active starter truck in the Atbara release-scene generator again (currently `MAN_TGS` is set as bootstrap starter on `chatgpt-edits` history).
3. **Atbara MVP loop:** Keep the complete first job (accept → load → drive → discharge → reward → save) working cleanly.
4. **Audio & UI polish:** Close remaining MVP audio gaps and HUD clarity items.
5. **Post-batch handoff:** Commit and update `PROJECT_CONTINUITY_HANDOFF.md` (and `AGENTS.md` when workflow/plan changes) after every batch.

## 5. Unity and verification restrictions

Do not run Unity, builds, tests, validators, import operations, or device checks unless the owner explicitly authorizes them. Static source inspection and Git operations are allowed.

When verification is authorized:
- Run only checks relevant to the change and report the exact command and outcome.
- Do not say a test passed unless it actually ran and passed.
- Do not treat editor generator code as proof that generated assets exist.
- Do not hand-edit Unity-generated project settings or package lock files. Let Unity own those files.
- Before a push, inspect the diff and ensure no unrelated or generated files are included.

If the same repair fails twice, stop. Report the likely cause, what was tried, and the specific evidence needed next. Do not repeat the same failed approach.

## 6. Product and gameplay guardrails

- Preserve the approved MVP: a connected player journey from menu and career setup through company hub, garage/workshop/contracts, loading, driving, physical discharge, reward, save, and continue.
- Prioritize a small, complete, playable first release over breadth.
- Construction materials and physical payload constraints matter: material identity, volume, mass, density, body capacity, and delivery progress must remain consistent.
- The world should read as Sudanese and construction-oriented, with believable settlements, quarries, stockpiles, workshops, job sites, and varied roads.
- Do not invent vehicle specifications, prices, contract values, locations, licensing claims, or technical facts. Mark temporary test data clearly and keep it isolated as required by the relevant project docs.
- Do not change truck identity, physics, gearbox, brakes, suspension, or other settled vehicle behavior unless explicitly requested.
- Extend existing systems where practical. Search for the current implementation before introducing a parallel system.
- Defer features outside the approved MVP unless the owner changes scope.

## 7. UI, localization, and controls

- Use `Docs/HeavyHaulers_UI_Design_Book.html` as the visual reference where it is consistent with the current approved gameplay and implementation.
- Support Arabic and English through the project's localization system; do not scatter hard-coded user-facing strings through gameplay code.
- Keep the driving interface LTR and do not mirror driving controls for Arabic.
- Show contextual controls only when the active truck has the relevant equipment and the action is currently possible.
- Keep UI values data-driven. Do not hard-code illustrative mock-up values as production specifications or live values.

## 8. Task completion report

Keep the final report concise and factual. Include:
- What changed and the exact files.
- Commit and branch, with a link when available.
- What was actually checked or executed, and what was not.
- Any unresolved conflict, dependency, or owner decision.

Do not use a fixed response template when it would hide important context. Never imply that unrun Unity checks, builds, tests, or device validation succeeded.
