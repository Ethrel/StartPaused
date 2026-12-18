using System.Diagnostics;
using Sandbox;
using Sandbox.Game.Gui;
using Sandbox.Game.Multiplayer;
using Sandbox.Game.World;
using Sandbox.Graphics.GUI;
using VRage.Utils;

namespace ClientPlugin;

/// <summary>
/// Pauses the game once per loaded world, as soon as the world has finished loading.
/// </summary>
/// <remarks>
/// The game itself only allows pausing when no multiplayer session is active, which means
/// worlds set to Offline. In Private, Friends or Online worlds this does nothing.
/// </remarks>
public class PauseOnLoad
{
    // The session already handled (paused, or skipped), so the world is paused only once
    private MySession handledSession;

    // Measures the settle delay after the world reports it is ready
    private readonly Stopwatch readyTimer = new Stopwatch();

    public void Update(Config config)
    {
        var session = MySession.Static;
        if (session == null)
        {
            // Back in the main menu: forget the previous world, so the next one pauses again
            handledSession = null;
            readyTimer.Reset();
            return;
        }

        if (ReferenceEquals(session, handledSession))
            return;

        if (!config.Enabled)
        {
            handledSession = session;
            return;
        }

        if (!IsWorldReady(session))
        {
            readyTimer.Reset();
            return;
        }

        if (!readyTimer.IsRunning)
            readyTimer.Start();

        if (readyTimer.Elapsed.TotalSeconds < config.DelaySeconds)
            return;

        handledSession = session;
        readyTimer.Reset();

        if (Sync.MultiplayerActive)
        {
            MyLog.Default.WriteLine($"{Plugin.Name}: Not pausing, the world is not in Offline mode");
            return;
        }

        if (MySandboxGame.IsPaused)
            return;

        // Same pause stack the Pause key toggles, so pressing Pause resumes the game.
        // (The Esc menu adds no pause of its own when the game is already paused, so it leaves ours in place.)
        MySandboxGame.PausePush();
        MyLog.Default.WriteLine($"{Plugin.Name}: Paused the game after the world finished loading");
    }

    private static bool IsWorldReady(MySession session)
    {
        return session.Ready
            && MySandboxGame.IsGameReady
            && MyGuiScreenGamePlay.Static != null
            && MyGuiScreenGamePlay.Static.State == MyGuiScreenState.OPENED;
    }
}
