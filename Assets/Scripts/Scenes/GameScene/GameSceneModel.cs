using System.Collections.Generic;
using Scripts.Features.DataGateway.Data;
using UnityEngine;

namespace Scripts.Scenes.GameScene
{
    /// <summary>
    /// POCO Model
    /// </summary>
    public class GameSceneModel
    {
        public string Id { get; set; }
        internal PlayerSettingsData StartupPlayerSettings { get; set; }
        internal bool Mute { get; set; }

        // The initialized master content version is fixed for the lifetime of the GameScene.
        internal Dictionary<string, (Texture2D Texture, int References)> Photos { get; } = new();
    }
}
