using UnityEngine;

namespace NoSlimes.UnityUtils.Runtime.GameSystems
{
    /// <summary>
    /// Explicit registration point for plain-C# <see cref="GameSystem"/>
    /// instances. Derive from this in game code and register systems in
    /// <see cref="RegisterSystems"/>
    /// </summary>
    [DefaultExecutionOrder(-900)]
    public abstract class GameSystemBootstrap : MonoBehaviour
    {
        private void Start()
        {
            if (!GameSystemManager.TryGetInstance(out GameSystemManager manager))
                return;

            RegisterSystems(manager);
        }

        protected abstract void RegisterSystems(GameSystemManager manager);
    }
}
