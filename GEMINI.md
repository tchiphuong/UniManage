# UniManage Project Rules

**ATTENTION AI ASSISTANTS (GitHub Copilot, Gemini, Cursor, Antigravity, etc.)**:

This project uses a structured agent configuration system:

## Rules (Always Applied)
- **`.agents/rules/coding-rules.md`** — Communication style and persona
- **`.agents/rules/backend-rules.md`** — Backend coding constraints (naming, architecture, DB patterns)

## Skills (On-Demand Reference)
- **`.agents/skills/unimanage-backend/SKILL.md`** — Architecture guide + code templates in `examples/`
- **`.agents/skills/unimanage-feature-workflow/SKILL.md`** — 5-step feature development workflow

**MANDATORY**: You MUST call `view_file` to read the relevant Rules, Skills, and code templates in `examples/` BEFORE generating or modifying any code. Writing or editing code without inspecting the relevant Skill in the current session is strictly forbidden.
