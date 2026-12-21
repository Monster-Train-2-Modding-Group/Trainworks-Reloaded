# Trainworks Reloaded -- Modding Framework for Monster Train 2

## About

Trainworks Reloaded is the core modding framework for Monster Train 2. Provides a schema-validated declarative JSON game data loader, runtime asset injection, localization, and framework for creating custom clans, cards, characters, relics, status effects, and keywords.

Trainworks Reloaded by itself does not change how the game behaves without any mods loaded, with exceptions for supporting anti-cheat with mods at request by Shiny Shoe Games.

## Installation

Trainworks Reloaded can be installed:
- via Thunderstore with Overwolf or any Mod Manager (Gale, Thunderstore Mod Manager, r2modmax)
- via Downloading Releases on Github as a BepInEx Plugin

For more details check out: https://github.com/Monster-Train-2-Modding-Group/Trainworks-Reloaded/wiki/Installing-Mods

## Compatibility

Trainworks (and mods in general) are able to be installed on any system that [BepInEx](https://bepinex.com/) supports.

Currently that is Windows, Linux, SteamDeck (SteamOS) and Android via the GameNative app (when installed with the version directly from their website).

BepInEx (via Doorstop) does not currently support Monster Train 2's Apple Silicon (ARM64) MacOS build, so unfortunately folks with MT2 on Mac will not be able to mod the game.

Likewise, modding is not supported on gaming consoles (XBox, PS5, Switch) as BepInEx does not work in these environments.

## Changelog

If you are a mod author for info on what changed on releases.

Please see the Changelog on GitHub Releases - https://github.com/Monster-Train-2-Modding-Group/Trainworks-Reloaded/releases

Additionally (and recommended), you can join the Shiny Shoe Discord (https://discord.gg/6qBCCMU8vP) #mt2-modding channel to be notified releases, changes to the framework, and bug fixes.

## Config

Trainworks ships with some configuration settings that can be checked at your Games install location. Check your mod manager

If installed manually for Windows via Steam this would be located at: C:\Program Files (x86)\Steam\steamapps\common\Monster Train 2\BepInEx\config

BepInEx should generate a TrainworksReloaded.Plugin.cfg file that can be used to configure certain utilities to make mod development easier.

## Support Policy

Trainworks Reloaded supports mods built using the JSON schema and public APIs. Guidelines for common programming related tasks are outlined in the [tutorial](https://github.com/Monster-Train-2-Modding-Group/Trainworks-Reloaded/wiki).

Mods that rely on undocumented behavior, bugs, runtime Harmony patches on framework methods, or internal (non-public) APIs will not be supported and may break on future updates.

**NOTE** Maintainers will not provide debugging or support for unvetted, AI-generated mods. If you are developing a mod, please ensure you are follow the project documentation, template guidelines, and tutorials before publishing, always test against the latest versions of dependent mods before publishing.

It is recommended to join the [Discord](https://discord.gg/6qBCCMU8vP) #mt2-modding for easy communication/coordination between other mod authors and maintainers.

## Bug reports

If you encounter a bug in the framework, we'd appreciate it if you [file an issue](https://github.com/Monster-Train-2-Modding-Group/Trainworks-Reloaded/issues) rather than attempting to implement a local workaround in your mod.

This lets us push an upstream fix that benefits all modders rather than having fixes siloed in individual mods. Thank you.