using NoSlimes.UnityUtils.Runtime.ActionStacks.Actions;
using System.Collections.Generic;
using UnityEngine;

namespace NoSlimes.UnityUtils.Runtime.ActionStacks
{
    public abstract class SingletonActionStackBase<TActionStack, TActionBase> : MonoBehaviour, IActionStack<TActionBase>
        where TActionStack : MonoBehaviour, IActionStack
        where TActionBase : class, IAction
    {
        private readonly ActionStack<TActionBase> actionStack = new();

        public event System.Action<TActionBase> OnActionPushed
        {
            add => actionStack.OnActionPushed += value;
            remove => actionStack.OnActionPushed -= value;
        }

        public event System.Action<TActionBase> OnActionPopped
        {
            add => actionStack.OnActionPopped += value;
            remove => actionStack.OnActionPopped -= value;
        }

        public event System.Action<TActionBase> OnActionBegun
        {
            add => actionStack.OnActionBegun += value;
            remove => actionStack.OnActionBegun -= value;
        }

        public event System.Action<TActionBase> OnActionInterrupted
        {
            add => actionStack.OnActionInterrupted += value;
            remove => actionStack.OnActionInterrupted -= value;
        }

        public event System.Action<TActionBase> OnActionResumed
        {
            add => actionStack.OnActionResumed += value;
            remove => actionStack.OnActionResumed -= value;
        }

        protected virtual bool PersistAcrossScenes => false;

        private static TActionStack _main;
        public static TActionStack Main
        {
            get
            {
                if (_main == null && Application.isPlaying)
                {
                    GameObject obj = new($"{typeof(TActionStack).Name}_Main");
                    _main = obj.AddComponent<TActionStack>();

                    if ((_main as SingletonActionStackBase<TActionStack, TActionBase>).PersistAcrossScenes)
                    {
                        DontDestroyOnLoad(obj);
                    }
                }
                return _main;
            }
        }

        private void Update() => actionStack.Update();

        private void LateUpdate() => actionStack.LateUpdate();

        private void OnDestroy()
        {
            if (_main == this)
                _main = null;

            // Unity's destruction order is undefined, so actions (and their GameObjects)
            // may already be gone. Drop them without invoking their lifecycle callbacks.
            actionStack.Clear(false);
        }

        public IReadOnlyList<IAction> Actions => actionStack.Actions;

        public IAction CurrentAction => actionStack.CurrentAction;

        public void PushAction(TActionBase action, bool reinitializeAction = true) => actionStack.PushAction(action, reinitializeAction);
        public void Pop() => actionStack.Pop();
        public void Pop(TActionBase action) => actionStack.Pop(action);
        public void Clear() => actionStack.Clear();
    }
}