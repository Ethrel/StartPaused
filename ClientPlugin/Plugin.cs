using System.Reflection;
using ClientPlugin.Settings;
using ClientPlugin.Settings.Layouts;
using Sandbox.Graphics.GUI;
using VRage.Plugins;

// Define assembly version when compiled by Pulsar
#if !LOCAL_BUILD
[assembly: AssemblyVersion("0.1.0.0")]
[assembly: AssemblyFileVersion("0.1.0.0")]

#endif
namespace ClientPlugin;

// ReSharper disable once UnusedType.Global
public class Plugin : IPlugin
{
    public const string Name = "StartPaused";
    public static Plugin Instance { get; private set; }
    private SettingsGenerator settingsGenerator;
    private readonly PauseOnLoad pauseOnLoad = new PauseOnLoad();

    [System.Runtime.CompilerServices.MethodImpl(
        System.Runtime.CompilerServices.MethodImplOptions.NoInlining
    )]
    public void Init(object gameInstance)
    {
        Instance = this;
        Instance.settingsGenerator = new SettingsGenerator();

        // No Harmony patches needed: the plugin only watches the game state in Update()
        // and calls the same pause method the Pause key uses.
    }

    public void Dispose()
    {
        Instance = null;
    }

    public void Update()
    {
        pauseOnLoad.Update(Config.Current);
    }

    // ReSharper disable once UnusedMember.Global
    public void OpenConfigDialog()
    {
        Instance.settingsGenerator.SetLayout<Simple>();
        MyGuiSandbox.AddScreen(Instance.settingsGenerator.Dialog);
    }
}
