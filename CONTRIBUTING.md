# Contributing to Trainworks-Reloaded

Thanks for wanting to help improve Trainworks-Reloaded.

## AI-Generated Code Policy
**This repository does not accept AI-generated pull requests.**
- All submitted code, JSON schemas, and documentation must be written and understood by the contributor.
- Do not submit wholesale LLM-generated code, refactors, or PR descriptions.
- Contributors must be able to explain their changes and respond to review feedback directly.
- Note that `AGENTS.md` exists solely to prevent AI coding tools used by downstream modders from generating broken code against this framework—it does **not** permit AI-generated contributions to this repo.

## Before Opening a Pull Request
- Check the official Wiki and existing public APIs/JSON schemas before changing core behavior.
- Keep logging minimal (error cases only; no spam in combat/per-frame code).
- Test your changes in-game and inspect both `BepInEx/LogOutput.log` and `logfile.log` for errors or assertion failures before submitting.