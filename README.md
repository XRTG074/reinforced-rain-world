# Reinforced Rain World
A BepInEx plugin that transforms Rain World into a reinforcement learning environment

## Quickstart
All you have to do is to put `reinforced_rain_world` folder into the `Path/To/RainWorld/RainWorld_Data/StreamingAssets/mods` and enable corresponding mod in Remix menu in the game.

Then, you can use `GymnasiumWrapper` class from `rain_world_environment.py` to create your environment. Once you are done, launch your script and then the game. If you see _Connection established_ in your terminal, then you are all set up!

>[!TIP]
> You can also copy contents of `TrainingArena` (only contents, not the folder!) into the `Path/To/RainWorld/RainWorld_Data/StreamingAssets/levels` and use `Testing_Lab` arena in Arena/Sandbox menu in the game

> [!NOTE]
> If you are using Proton/Wine to launch the game and the mod does not work, try installing `winhttp` using Protontricks/Winetricks