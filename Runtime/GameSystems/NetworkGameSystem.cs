#if USE_NGO
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace NoSlimes.UnityUtils.Runtime.GameSystems
{
    /// <summary>
    /// Networked gameplay system. Registers on network spawn and unregisters on
    /// despawn, so only spawned instances are driven by the manager.
    /// </summary>
    public abstract class NetworkGameSystem : NetworkBehaviour, IGameSystem
    {
        [SerializeField] private int inspectorUpdateOrder = 0;
        [SerializeField] private bool logLifecycleEventsInspector = false;

        public int UpdateOrder { get; protected set; } = 0;
        public bool LogLifecycleEvents { get; protected set; } = false;

        private bool _isEnabled = true;
        public bool IsEnabled
        {
            get => _isEnabled;
            set
            {
                _isEnabled = value;
                if (_isEnabled)
                    OnSystemEnabled();
                else
                    OnSystemDisabled();
            }
        }
        public bool IsInitialized { get; private set; } = false;

        protected GameSystemManager Manager { get; private set; }

        public void InitializeSystem(GameSystemManager manager, int updateOrder = int.MinValue, bool logLifecycleEvents = false)
        {
            Manager = manager;
            if (Manager == null)
            {
                IsInitialized = false;
            }
            else
            {
                UpdateOrder = updateOrder != int.MinValue ? updateOrder : inspectorUpdateOrder;
                LogLifecycleEvents = logLifecycleEvents || logLifecycleEventsInspector;

                IsInitialized = Initialize();
            }
        }

        public sealed override void OnNetworkSpawn()
        {
            base.OnNetworkSpawn();

            if (GameSystemManager.TryGetInstance(out GameSystemManager manager))
                manager.RegisterGameSystem(this);
        }

        public sealed override void OnNetworkDespawn()
        {
            if (Manager != null)
                Manager.UnregisterGameSystem(this);
            else
                ShutdownSystem();

            base.OnNetworkDespawn();
        }

        protected virtual void OnDisable()
        {
            if (Manager != null)
                Manager.UnregisterGameSystem(this);
        }

        public void ShutdownSystem()
        {
            if (!IsInitialized) return;

            Shutdown();
            IsInitialized = false;
        }

        public void UpdateSystem()
        {
            if (IsEnabled && IsInitialized)
            {
                SystemUpdate();
            }
        }

        public void FixedUpdateSystem()
        {
            if (IsEnabled && IsInitialized)
            {
                SystemFixedUpdate();
            }
        }

        public void LateUpdateSystem()
        {
            if (IsEnabled && IsInitialized)
            {
                SystemLateUpdate();
            }
        }

        public virtual void OnPostInitializeSystems() { }
        public virtual void ActiveSceneChanged(Scene newScene) { }

        protected virtual bool Initialize() { return true; }
        protected virtual void Shutdown() { }
        protected virtual void OnSystemEnabled() { }
        protected virtual void OnSystemDisabled() { }
        protected virtual void SystemUpdate() { }
        protected virtual void SystemFixedUpdate() { }
        protected virtual void SystemLateUpdate() { }
    }
}
#endif
