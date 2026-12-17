using System;
using Monocle;

namespace Celeste.Mod.ReZeroEffect;

public class ReZeroEffectModule : EverestModule
{
    public static ReZeroEffectModule Instance { get; private set; }

    public override Type SettingsType => typeof(ReZeroEffectModuleSettings);
    public static ReZeroEffectModuleSettings Settings => (ReZeroEffectModuleSettings)Instance._Settings;

    public override Type SessionType => typeof(ReZeroEffectModuleSession);
    public static ReZeroEffectModuleSession Session => (ReZeroEffectModuleSession)Instance._Session;

    public override Type SaveDataType => typeof(ReZeroEffectModuleSaveData);
    public static ReZeroEffectModuleSaveData SaveData => (ReZeroEffectModuleSaveData)Instance._SaveData;

    public ReZeroEffectModule()
    {
        Instance = this;
#if DEBUG
        // debug builds use verbose logging
        Logger.SetLogLevel(nameof(ReZeroEffect), LogLevel.Verbose);
#else
        // release builds use info logging to reduce spam in log files
        Logger.SetLogLevel(nameof(ReZeroEffect), LogLevel.Info);
#endif
    }

    public override void Load() {
        On.Celeste.Player.Added += OnPlayerAdded;
    }

    public override void Unload() {
        On.Celeste.Player.Added -= OnPlayerAdded;
    }

    private void OnPlayerAdded(On.Celeste.Player.orig_Added orig, Player self, Scene scene) {
        orig(self, scene);
        Audio.Play("event:/deg00se_rezeroeffect_death", self.Position);
    }
}
