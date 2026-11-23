using UnityEngine;

namespace _Project.Develop.Runtime.App.Navigation
{
    [CreateAssetMenu(fileName = "GameNavigationConfig", menuName = "Game/Config/GameNavigationConfig")]
    public sealed class GameNavtigationConfig : ScriptableObject
    {
        [field: SerializeField] public string GameplaySceneName { get; private set; }
        [field: SerializeField] public string MainMenuSceneName { get; private set; }
    }
}
