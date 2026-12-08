using UnityEngine;
using UnityEngine.SceneManagement;

namespace NoSlimes.UnityUtils.Runtime.GameSystems
{
    public abstract class MonoGameSystem : MonoBehaviour, IGameSystem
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

        protected virtual void OnEnable()
        {
            if (GameSystemManager.TryGetInstance(out GameSystemManager manager))
                manager.RegisterGameSystem(this);
        }

        protected virtual void OnDisable()
        {
            if (Manager != null)
                Manager.UnregisterGameSystem(this);
            else
                ShutdownSystem();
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
