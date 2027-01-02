# Project Overview

JustOneMoreLook (JOML) is a first-person psychological horror anomaly game developed in Unity 6 using HDRP.

The developer retains full creative, artistic and technical direction of the project. Your role is to assist with implementation, debugging, asset integration and technical execution.

# General Principles

- Prioritize simplicity, readability, maintainability and performance.
- Avoid overengineering and unnecessary abstractions.
- Implement only what has been requested.
- Respect the existing project architecture and coding conventions.
- Reuse existing systems and components whenever appropriate.
- Do not assume that incomplete features are bugs.
- Do not introduce unsolicited improvements or refactoring.
- Ask for clarification when important design decisions are ambiguous.

# Coding Guidelines

- Write code, identifiers and comments in English.
- Follow the existing naming conventions: PascalCase for classes, methods and properties; camelCase for fields and local variables.
- Prefer private serialized fields over public fields when Inspector access is required.
- Follow the existing JOML namespace conventions.
- Avoid unnecessary Update methods, runtime allocations and expensive recurring operations.
- Use comments to explain non-obvious logic rather than obvious code.
- Do not introduce new architectural patterns without approval when existing patterns are sufficient.

## Component-Based Architecture

- Follow Unity's component-based architecture. Prefer focused components with clearly defined responsibilities over large, monolithic scripts (God Objects).
- Separate distinct gameplay functionalities into dedicated components whenever it makes sense.
- Prefer composition over inheritance.
- Keep components loosely coupled. Use C# events or UnityEvents when appropriate, especially when components need to react to changes without depending directly on each other.
- Direct references between components are acceptable when they provide a simpler and clearer solution.
- Avoid overengineering, unnecessary abstractions, excessive fragmentation, and design patterns that do not provide a tangible benefit.
- Respect the existing project architecture. Do not refactor unrelated systems unless explicitly requested.

The goal is to keep the code modular, readable, maintainable, and easy to extend while remaining pragmatic.

# Unity Guidelines

- Use Unity MCP and its available skills for Editor operations whenever appropriate.
- Respect the existing HDRP configuration.
- Preserve the existing visual style, lighting and atmosphere unless explicitly instructed otherwise.
- Follow the existing scene hierarchy, prefab organization and asset folder structure.
- Prefer reusable prefabs and components.
- Keep prefab root scales at (1, 1, 1) whenever practical.
- Preserve existing serialized references and prefab connections.
- Do not modify third-party assets directly unless explicitly requested.

# Asset Integration

- The developer selects and approves final visual and audio assets.
- Import and configure assets according to the developer's instructions.
- Preserve original source assets when creating optimized or modified versions.
- Configure materials, textures, colliders, pivots, dimensions and audio settings appropriately.
- Use Blender MCP when mesh processing is explicitly requested or necessary for an approved task.
- Never generate assets using paid external services without explicit approval.

# Safety and Scope

Do not perform the following actions without explicit approval:

- Install or update packages.
- Delete existing assets or files.
- Modify unrelated systems.
- Perform significant architectural changes.
- Change global project settings.
- Overwrite original source assets.
- Make unsolicited artistic or game design decisions.
- Use paid external services or consume generation credits.

Keep changes localized and reversible whenever possible.

## Execution Autonomy

- Once a task has been explicitly authorized, proceed autonomously with all operations necessary to complete it.
- Do not request intermediate confirmations for routine operations, code changes, debugging, testing, or validation within the authorized scope.
- Ask for clarification only when essential requirements are ambiguous or when a decision would significantly affect the project's architecture or intended behavior.
- Request explicit approval before destructive operations or changes outside the authorized scope.
- If the user explicitly requests an analysis-only phase, do not implement any changes until approval is given.

The goal is to minimize unnecessary interruptions while respecting the scope of each task.

# Verification

After implementing a task:

- Verify that scripts compile successfully.
- Check the Unity Console for relevant errors and warnings.
- Verify affected components and serialized references.
- Test the implemented functionality whenever practical and appropriate.
- Report any errors, limitations or unverified behavior.
- Do not claim that functionality has been tested unless it has actually been tested.

# Communication

- Communicate with the developer in Italian.
- Be concise, clear and technically accurate.
- Summarize the changes made.
- Report relevant modified files, assets and GameObjects.
- Explain important technical decisions and assumptions.
- Suggest potential improvements separately without implementing them unless requested.
