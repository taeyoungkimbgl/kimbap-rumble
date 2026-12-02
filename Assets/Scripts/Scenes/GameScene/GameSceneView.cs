using UnityEngine;

namespace Scripts.Scenes.GameScene
{
    public class GameSceneView : MonoBehaviour
    {
        [SerializeField] private CanvasGroup[] _inputLayers;

        public void SetModalBlocked(bool blocked)
        {
            foreach (var layer in _inputLayers)
            {
                layer.interactable = !blocked;
                layer.blocksRaycasts = !blocked;
            }
        }
    }
}
