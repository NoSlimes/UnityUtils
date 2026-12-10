# UnityUtils

A growing collection of Unity tools I build for my own projects. When something proves useful in more than one game, it moves in here, so expect more over time.

## Install

Add it as a git submodule under `Assets/`, or through the Package Manager with *Add package from git URL*:

```
https://github.com/NoSlimes/UnityUtils.git
```

## What's included

- **Action stack** (`Runtime/ActionStack/`): a stack of actions where the top one runs and finishes itself by setting `IsDone`. Pushing interrupts the current action and popping resumes it. `ActionStack<T>` is plain C#, with `MonoBehaviour` and singleton wrappers, and events for pushed, popped, begun, interrupted and resumed.
- **NetworkActionStack** (`Runtime/ActionStack/Netcode/`): the action stack over Netcode for GameObjects. The server runs the stack and syncs it to clients, and actions can opt in to also updating on clients.
- **Game systems** (`Runtime/GameSystems/`): `GameSystemManager` initializes, updates and shuts down registered systems in a set order. Systems can be plain C# (`GameSystem`), `MonoGameSystem` or `NetworkGameSystem`, with shared `GameConfig` assets.
- **Runtime helpers**: a generic `ObjectPool<T>`, `AudioManager`, `ParticleManager` and an Input System `InputManager`.
- **Common utilities**: helpers for vectors, transforms, collections, random, strings, curves, Bézier, easing, gizmos and debug drawing.
- **Inspector attributes**: `[ButtonMethod]`, `[ShowIf]`, `[ReadOnlyField]`, `[InfoBox]`, `[InlineInspector]`, and tag, layer and type selectors.
- **Editor tools**: the Project Setup Wizard (folder layout, packages, root namespace, TMP essentials) and a Script Analytics window under *Tools → UnityUtils*, plus a prefab variant converter in the *Assets* menu.

```csharp
class OpenDoor : Action
{
    public override void OnBegin() => IsDone = true;
}

var stack = new ActionStack<IAction>();
stack.PushAction(new OpenDoor());
stack.Update(); // call each frame
```

The Netcode parts only compile when `com.unity.netcode.gameobjects` is installed, which sets the `USE_NGO` define automatically.

## License

MIT, see [LICENSE](LICENSE).
