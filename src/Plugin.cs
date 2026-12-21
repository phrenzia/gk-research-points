using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using UnityEngine;

namespace GKResearchPoints
{
    /// <summary>
    /// Keeps red and green research points topped up. Blue joins in once you've earned your first blue point
    /// the normal way; that's remembered in your save.
    /// </summary>
    [BepInPlugin("gkresearchpoints.points", "GK Research Points", "0.1.0")]
    public class Plugin : BaseUnityPlugin
    {
        public static ManualLogSource Log;
        const string BlueFlag = "gkrp_blue_unlocked"; // a player param, saved with the game

        ConfigEntry<int> _amount;
        ConfigEntry<bool> _red, _green, _blue;
        float _next;

        void Awake()
        {
            Log = Logger;
            _amount = Config.Bind("Points", "KeepAt", 999, new ConfigDescription("Points are topped back up to this whenever they drop below it.", new AcceptableValueRange<int>(1, 99999)));
            _red = Config.Bind("Points", "Red", true, "Unlimited red points.");
            _green = Config.Bind("Points", "Green", true, "Unlimited green points.");
            _blue = Config.Bind("Points", "Blue", true, "Unlimited blue points, once you've earned your first blue point.");
            Log.LogInfo("GK Research Points 0.1.0 loaded.");
        }

        void Update()
        {
            if (Time.unscaledTime < _next) return;
            _next = Time.unscaledTime + 0.25f;
            if (!MainGame.game_started || MainGame.me == null || MainGame.me.player == null || MainGame.me.save == null) return;
            var p = MainGame.me.player;
            try
            {
                // blue unlocks the first time you have a blue point you earned yourself
                if (p.GetParam(BlueFlag) < 0.5f && p.GetParam("b") > 0f)
                {
                    p.SetParam(BlueFlag, 1f);
                    Log.LogInfo("Blue research points unlocked: they're unlimited from now on.");
                }
                int keep = _amount.Value;
                if (_red.Value) Top(p, "r", keep);
                if (_green.Value) Top(p, "g", keep);
                if (_blue.Value && p.GetParam(BlueFlag) >= 0.5f) Top(p, "b", keep);
            }
            catch (System.Exception e) { Log.LogWarning(e.Message); _next = Time.unscaledTime + 5f; }
        }

        static void Top(WorldGameObject p, string id, int keep)
        {
            if (p.GetParam(id) < keep) p.SetParam(id, keep);
        }
    }
}
