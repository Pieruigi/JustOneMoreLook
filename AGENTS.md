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
- Prefer component-based architecture and event-driven communication where appropriate.
- Avoid unnecessary Update methods, runtime allocations and expensive recurring operations.
- Use comments to explain non-obvious logic rather than obvious code.
- Keep scripts focused on their responsibilities.
- Do not introduce new architectural patterns without approval when existing patterns are sufficient.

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
