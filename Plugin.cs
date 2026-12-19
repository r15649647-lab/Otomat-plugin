using System;
using System.Linq;
using UnityEngine;
using Exiled.API.Features;
using Exiled.API.Interfaces;
using UserSettings.ServerSpecific;

namespace OtomatEklentisi
{
    public class Config : IConfig
    {
        public bool IsEnabled { get; set; } = true;
        public bool Debug { get; set; } = false;
        public int KullanmaSiniri { get; set; } = 1;
    }

    public class AnaEklenti : Plugin<Config>
    {
        public static AnaEklenti Instance { get; private set; }
        public override string Name => "OtomatEklentisi";
        public override string Author => "VakifGelistirici";
        public override Version Version => new Version(1, 0, 0);

        private const int TusId = 7410;
        private ServerSpecificSettingBase[] _ayarlar;

        public override void OnEnabled()
        {
            Instance = this;
            Exiled.Events.Handlers.Server.RoundStarted += OtomatSistemi.Baslat;
            Exiled.Events.Handlers.Server.RestartingRound += OtomatSistemi.Temizle;

            _ayarlar = new ServerSpecificSettingBase[]
            {
                new SSGroupHeader("Vakif Otomat Sistemi"),
                new SSKeybindSetting(TusId, "Otomati Kullan", KeyCode.K, hint: "Otomatin onunde basin.")
            };

            var mevcut = ServerSpecificSettingsSync.DefinedSettings ?? Array.Empty<ServerSpecificSettingBase>();
            ServerSpecificSettingsSync.DefinedSettings = mevcut.Concat(_ayarlar).ToArray();
            ServerSpecificSettingsSync.SendToAll();
            ServerSpecificSettingsSync.ServerOnSettingValueReceived += TusBasildi;

            base.OnEnabled();
        }

        public override void OnDisabled()
        {
            Exiled.Events.Handlers.Server.RoundStarted -= OtomatSistemi.Baslat;
            Exiled.Events.Handlers.Server.RestartingRound -= OtomatSistemi.Temizle;
            ServerSpecificSettingsSync.ServerOnSettingValueReceived -= TusBasildi;

            if (_ayarlar != null && ServerSpecificSettingsSync.DefinedSettings != null)
            {
                ServerSpecificSettingsSync.DefinedSettings = ServerSpecificSettingsSync.DefinedSettings.Except(_ayarlar).ToArray();
                ServerSpecificSettingsSync.SendToAll();
            }

            OtomatSistemi.Temizle();
            Instance = null;
            base.OnDisabled();
        }

        private void TusBasildi(ReferenceHub hub, ServerSpecificSettingBase ayar)
        {
            if (ayar is SSKeybindSetting tus && tus.SettingId == TusId && tus.SyncIsPressed)
            {
                Player p = Player.Get(hub);
                if (p != null)
                {
                    OtomatSistemi.Kullan(p, out string msg);
                    p.ShowHint(msg, 3.5f);
                }
            }
        }
    }
}
