# GitHub Copilot Instructions for Star Wars - The Force (Continued)

## Mod Overview and Purpose

The Star Wars - The Force (Continued) mod for RimWorld adds RPG-leveling, alignment, and force powers to the game. This mod builds upon the work of Xen and Jecrell, adding new features to the Star Wars theme that fans of the franchise will enjoy. The mod requires Jecstools and should be loaded below it in the mod list. The mod is no longer being updated, but permission is granted to all modders to remix, recreate, and reuse the assets and code created by the developers.

## Key Features and Systems

The Star Wars - The Force (Continued) mod adds several key features and systems to the game, including:

- Force sensitive trait: Characters must have this trait to gain force powers.
- Force XP: Characters gain force XP through working and can use this to discover new force powers.
- Force alignment: Characters can have a light or dark side alignment, which affects the force powers they can use and the abilities of their opponents.
- Force powers: Characters can learn and use a variety of force powers, including mind control, levitation, and lightsaber combat.
- Force meditation: Characters can meditate to improve their force abilities and gain XP.

## Coding Patterns and Conventions

The Star Wars - The Force (Continued) mod follows a number of coding patterns and conventions, including:

- XML integration: The mod uses XML files to define various game elements such as abilities, weapons, and races.
- Harmony patching: The mod uses Harmony patching to modify existing RimWorld code and add new functionality.

## XML Integration

The Star Wars - The Force (Continued) mod uses a variety of XML files to define game elements such as abilities, weapons, and races. The XML files are located in the `Defs` folder and are organized into subfolders based on the type of element being defined. Each XML file contains a number of `Defs` elements, each of which defines a specific game element such as an ability or weapon.

## Harmony Patching

The Star Wars - The Force (Continued) mod uses Harmony patching to modify existing RimWorld code and add new functionality. Harmony patching allows modders to insert their own code into the game's codebase, allowing them to change the behavior of the game without modifying the original code. This is an important technique for modders, as it allows them to add new features to the game without having to maintain their own versions of the game's code.

## Suggestions for Copilot

When using GitHub Copilot to assist with the Star Wars - The Force (Continued) mod, here are some suggestions:

- Use XML integration: When working with XML files, use XML integration to quickly insert new `Defs` elements into the file.
- Use Harmony patching: When modifying existing RimWorld code, use Harmony patching to insert your own code into the game's codebase.
- Use coding patterns and conventions: Follow the coding patterns and conventions used in the Star Wars - The Force (Continued) mod to ensure that your code is consistent with the rest of the mod.
- Use error reporting: If you encounter any errors while working on the mod, use the Discord channel for error reporting to get help from other modders and the developers.

## Project Solution Guidelines
- Relevant mod XML files are included as Solution Items under the solution folder named XML, these can be read and modified from within the solution.
- Use these in-solution XML files as the primary files for reference and modification.
- The `.github/copilot-instructions.md` file is included in the solution under the `.github` solution folder, so it should be read/modified from within the solution instead of using paths outside the solution. Update this file once only, as it and the parent-path solution reference point to the same file in this workspace.
- When making functional changes in this mod, ensure the documented features stay in sync with implementation; use the in-solution `.github` copy as the primary file.
- In the solution is also a project called Assembly-CSharp, containing a read-only version of the decompiled game source, for reference and debugging purposes.
- For any new documentation, update this copilot-instructions.md file rather than creating separate documentation files.


## Temporary files

- Do not create temporary files, build output, test artifacts, or Copilot session
  folders inside the mod root.
- Store temporary artifacts under `%USERPROFILE%\CopilotTemp\[modname]`.
- Direct build and test output there as well, without changing project settings.
- Clean up task-specific temporary artifacts when finished.

## Hard rules (must follow)
- Do NOT run commands that modify the repo (no git commit, git apply, dotnet format) unless explicitly asked.
- Prefer minimal reads: read only the smallest code region needed (around the suspicious lines).
- Use SonarQubeMCP to query SonarQube issues and quality gates for this project before addressing SonarQube findings.
- Use RimworldMCP to inspect RimWorld logs, exceptions, loaded mods, and game definitions when relevant.
- Use ModIssuesMCP's `get_mod_issues` tool to retrieve this mod's Trello issues when requested. Pass the absolute mod root containing `About\About.xml` as `mod_path`, not the `Source` folder; if unsure, ask the user. Check the freshness metadata; cached issues may not be current.
- MCP tools may require enabling or approval in Visual Studio. Report unavailable tools or errors rather than guessing results.

