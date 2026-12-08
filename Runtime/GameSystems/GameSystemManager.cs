using NoSlimes.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace NoSlimes.UnityUtils.Runtime.GameSystems
{
    public class GameSystemManager : MonoBehaviour
    {
        private static readonly DLogCategory logGameSystemManager = new("GameSystemManager", Color.white);

        [SerializeField] private bool logLifecycleEvents = false;

        [Header("System Configs")]
        [SerializeField] private List<GameConfig> systemConfigs = new();

        private static GameSystemManager _instance;
        private static bool loggedMissingInstance = false;

        public static GameSystemManager Instance
        {
            get
            {
                TryGetInstance(out GameSystemManager manager);
                return manager;
            }
        }

        /// <summary>
        /// Finds the manager without throwing. Used by self-registering systems,
        /// which may enable before or after the manager's own Awake.
        /// </summary>
        public static bool TryGetInstance(out GameSystemManager manager)
        {
            if (_instance == null)
                _instance = FindAnyObjectByType<GameSystemManager>();

            manager = _instance;

            if (manager != null)
            {
                loggedMissingInstance = false;
                return true;
            }

            if (!loggedMissingInstance)
            {
                loggedMissingInstance = true;
                DLogger.LogDevError("No GameSystemManager instance found in the scene.", category: logGameSystemManager);
            }

            return false;
        }

        private readonly Dictionary<Type, IGameSystem> gameplaySystems = new();
        private List<IGameSystem> sortedSystems = new();

        private bool isInitialized = false;
        private bool sortDirty = false;

        /// <summary>
        /// Registers a system. 
        /// </summary>
        public void RegisterGameSystem(IGameSystem system, int updateOrder = int.MinValue)
        {
            if (system == null) return;

            Type type = system.GetType();
            if (gameplaySystems.ContainsKey(type))
            {
                DLogger.LogDevWarning($"A system of type:{type.Name} is already registered. Skipping duplicate.", category: logGameSystemManager);
                return;
            }

            system.InitializeSystem(this, updateOrder, logLifecycleEvents);
            gameplaySystems.Add(type, system);
            sortDirty = true;

            if (isInitialized)
            {
                if (logLifecycleEvents)
                    DLogger.LogDev($"System '{type.Name}' registered after initialization. Calling OnPostInitializeSystems manually.", category: logGameSystemManager);

                system.OnPostInitializeSystems();
            }

            SortSystemsIfDirty();
        }

        /// <summary>
        /// Unregisters a system
        /// </summary>
        public void UnregisterGameSystem(IGameSystem system)
        {
            if (system == null) return;

            Type type = system.GetType();
            if (!gameplaySystems.TryGetValue(type, out IGameSystem registered) || !ReferenceEquals(registered, system))
                return;

            gameplaySystems.Remove(type);
            system.ShutdownSystem();
            sortDirty = true;

            SortSystemsIfDirty();
        }

        public T GetGameSystem<T>() where T : class, IGameSystem
        {
            return gameplaySystems.TryGetValue(typeof(T), out IGameSystem system) && system is T typed ? typed : null;
        }

        public static T FindGameSystem<T>() where T : class, IGameSystem
        {
            if (!TryGetInstance(out GameSystemManager manager))
                return null;

            return manager.GetGameSystem<T>();
        }

        /// <summary>
        /// First assigned config of type T, or null.
        /// </summary>
        public T GetConfig<T>() where T : GameConfig
        {
            T found = null;

            foreach (GameConfig config in systemConfigs)
            {
                if (config is T typed)
                {
                    if (found != null)
                    {
                        DLogger.LogDevWarning($"Multiple {typeof(T).Name} configs assigned; using the first.", category: logGameSystemManager);
                        break;
                    }

                    found = typed;
                }
            }

            return found;
        }

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                DLogger.LogDevWarning("Multiple GameSystemManager instances detected. Destroying duplicate.", category: logGameSystemManager);
                enabled = false;
                Destroy(gameObject);
                return;
            }

            _instance = this;
            loggedMissingInstance = false;
            DontDestroyOnLoad(gameObject);
        }

        private void Start()
        {
            isInitialized = true;

            // Snapshot: a system may register or unregister during post-initialization.
            IGameSystem[] systems = gameplaySystems.Values.ToArray();
            foreach (IGameSystem system in systems)
                system.OnPostInitializeSystems();
        }

        private void OnEnable()
        {
            if (_instance != this) return;

            SceneManager.activeSceneChanged += OnActiveSceneChanged;
        }

        private void OnDisable()
        {
            SceneManager.activeSceneChanged -= OnActiveSceneChanged;
        }

        private void OnActiveSceneChanged(Scene oldScene, Scene newScene)
        {
            if (logLifecycleEvents)
                DLogger.LogDev($"Scene changed from '{oldScene.name}' (Index: {oldScene.buildIndex}) to '{newScene.name}' (Index: {newScene.buildIndex}).", category: logGameSystemManager);

            // Snapshot: a system may unregister itself while handling the event.
            IGameSystem[] systems = sortedSystems.ToArray();
            foreach (IGameSystem system in systems)
            {
                if (gameplaySystems.TryGetValue(system.GetType(), out IGameSystem registered) && ReferenceEquals(registered, system))
                    system.ActiveSceneChanged(newScene);
            }
        }

        private void SortSystemsIfDirty()
        {
            if (!sortDirty) return;

            sortedSystems = gameplaySystems.Values.OrderBy(s => s.UpdateOrder).ToList();
            sortDirty = false;
        }

        private void Update()
        {
            foreach (IGameSystem system in sortedSystems)
                system.UpdateSystem();
        }

        private void FixedUpdate()
        {
            foreach (IGameSystem system in sortedSystems)
                system.FixedUpdateSystem();
        }

        private void LateUpdate()
        {
            foreach (IGameSystem system in sortedSystems)
                system.LateUpdateSystem();
        }
    }
}
