using NoSlimes.UnityUtils.Runtime.ActionStacks.Actions;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace NoSlimes.UnityUtils.Runtime.ActionStacks
{

    public class ActionStack : MonoBehaviour, IActionStack<IAction>
    {
        private readonly ActionStack<IAction> actionStack = new();

        public IReadOnlyList<IAction> Actions => actionStack.Actions;
        public IAction CurrentAction => actionStack.CurrentAction;

        public event System.Action<IAction> OnActionPushed
        {
            add => actionStack.OnActionPushed += value;
            remove => actionStack.OnActionPushed -= value;
        }

        public event System.Action<IAction> OnActionPopped
        {
            add => actionStack.OnActionPopped += value;
            remove => actionStack.OnActionPopped -= value;
        }

        public event System.Action<IAction> OnActionBegun
        {
            add => actionStack.OnActionBegun += value;
            remove => actionStack.OnActionBegun -= value;
        }

        public event System.Action<IAction> OnActionInterrupted
        {
            add => actionStack.OnActionInterrupted += value;
            remove => actionStack.OnActionInterrupted -= value;
        }

        public event System.Action<IAction> OnActionResumed
        {
            add => actionStack.OnActionResumed += value;
            remove => actionStack.OnActionResumed -= value;
        }

        private void Update() => actionStack.Update();
        private void LateUpdate() => actionStack.LateUpdate();
        private void OnDestroy()
        {
            // Actions may already be destroyed during scene teardown; don't invoke them.
            actionStack.Clear(false);
        }

        public void PushAction(IAction action, bool reinitializeAction = true) => actionStack.PushAction(action, reinitializeAction);
        public void Pop(IAction action) => actionStack.Pop(action);
        public void Pop() => actionStack.Pop();
        public void Clear() => actionStack.Clear();
    }
}