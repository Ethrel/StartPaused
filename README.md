# Start Paused

> **AI-assisted project:** this plugin was made by a programmer working with Claude, Anthropic's AI assistant.
> Claude wrote much of the code and documentation; a human directed the work, reviewed it and tested it in-game.

A [Pulsar](https://github.com/SpaceGT/Pulsar) client plugin for Space Engineers 1 that pauses the game
as soon as a world finishes loading. Start a long load, walk away, and come back to a paused game.

Press **Pause** to resume. (Esc opens the menu as usual; closing it leaves the game paused.)

Works well with Pulsar's `-continue` flag, which loads your last world straight from launch.

## Limits

- **Offline worlds only.** Space Engineers can only pause worlds whose Online Mode is Offline.
  In Private, Friends or Online worlds the plugin does nothing.
  To change it: Load Game → select the world → Edit Settings → Online Mode: Offline.

## Settings

Open the plugin's settings from Pulsar's plugin list.

- **Enabled**: turns the pause on or off.
- **Delay**: seconds to wait after the world reports it is ready before pausing (default 1).

## Building

Built from the [CometWorks client plugin template](https://github.com/CometWorks/client-plugin-template).
Needs the .NET 10 SDK. Run `dotnet build`. The Space Engineers install is found through Steam;
to set it by hand, put `<Bin64>` in a `Directory.Build.props.user` file (not committed).

To test a working copy, start Pulsar with `-sources`, add this folder with the Sources button,
then tick **Start Paused** in the plugin list and restart.
