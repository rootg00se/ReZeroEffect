using System;
using Monocle;
using System.Linq;
using Microsoft.Xna.Framework;

namespace Celeste.Mod.ReZeroEffect;

public class ReZeroEffectModule : EverestModule
{
    private static bool diedWithGolden = false;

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
        On.Celeste.Player.Die += OnPlayerDie;
    }

    public override void Unload() {
        On.Celeste.Player.Added -= OnPlayerAdded;
        On.Celeste.Player.Die -= OnPlayerDie;
    }

    private static PlayerDeadBody OnPlayerDie(On.Celeste.Player.orig_Die orig, Player self, Vector2 direction, bool evenIfInvincible, bool registerDeathInStats) {
        bool hadGolden = self.Leader.Followers.Any(f => 
            f.Entity is Strawberry strawb && strawb.Golden && !strawb.Winged
        );

        PlayerDeadBody body = orig(self, direction, evenIfInvincible, registerDeathInStats);

        if (body != null) {
            diedWithGolden = hadGolden;
        }

        return body;
    }

    private static void OnPlayerAdded(On.Celeste.Player.orig_Added orig, Player self, Scene scene) {
        orig(self, scene);

        if (diedWithGolden) {
            Audio.Play("event:/deg00se_rezeroeffect_death_berry", self.Position);
        } else {
            Audio.Play("event:/deg00se_rezeroeffect_death", self.Position);
        }
    }
}
