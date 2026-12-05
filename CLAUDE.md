# BTD-7

A 2D tower defense game made in Unity 6 (6000.3) with URP 2D and the Input System package.

## Code style

### Naming

| Kind | Style | Example |
|---|---|---|
| Private and protected fields, including `[SerializeField]` fields | camelCase, **no `_` prefix** | `private float moveSpeed;` |
| Public fields and properties | PascalCase | `public float MoveSpeed { get; set; }` |
| Methods (any access level) | PascalCase | `public void SetDirection(...)`, `private void Awake()` |
| Classes, structs, interfaces, enums | PascalCase. Interfaces start with `I` | `PlayerMovement`, `IDamageable` |
| Constants | PascalCase | `private const string MoveActionPath = "Player/Move";` |
| Parameters and local variables | camelCase | `Vector2 direction` |
| Events | PascalCase, named `On...` | `public event EventHandler<Vector2> OnSelected;` |

Do **not** prefix private fields with `_` (not `_moveSpeed`, not `m_moveSpeed`).

Because private fields and parameters are both camelCase, they can share a name. When a parameter has the same name as a field, write `this.` for the field. Without it the assignment goes to the parameter and silently does nothing:

```csharp
public void SetDirection(Vector2 direction)
{
    this.direction = Vector2.ClampMagnitude(direction, 1f);
}
```

Don't name a field after a member that `MonoBehaviour` or `Component` already has, such as `rigidbody`, `collider`, `renderer`, `camera`, `transform` or `name`. Use something like `body` or `spriteRenderer` instead.

### Renaming serialized fields

Unity stores `[SerializeField]` and public fields by name in scenes, prefabs and ScriptableObjects. Renaming one in code loses its saved value everywhere unless you keep the old name with `[FormerlySerializedAs]`:

```csharp
using UnityEngine.Serialization;

[FormerlySerializedAs("_moveSpeed")]
[SerializeField] private float moveSpeed = 5f;
```

Some older code in the repo still uses `_` prefixes. When renaming those fields, add `[FormerlySerializedAs]` so no scene or prefab loses its values.

### Structure

- Namespaces follow the folder path: `Assets/Game/Player/PlayerMovement.cs` → `namespace Assets.Game.Player`.
- One `MonoBehaviour` per file, and the file name matches the class name.
- Prefer `[SerializeField] private` fields over public fields for Inspector references. Expose read access through a property when other code needs it.
- Keep input, logic and visuals in separate components. For example, the player is `PlayerMoveInput` (reads input), `PlayerMovement` (moves a `Rigidbody2D` and knows nothing about input) and `PlayerController` (connects the two).

## Project layout

- `Assets/Game/Core/`: shared systems (event bus, pooling, registry, resource systems, targeting).
- `Assets/Game/<Feature>/`: feature code (`Tower`, `Projectile`, `Enemy`, `Player`, `UI`, `Presentation`).
- `Assets/Game/Platform/Inputs/`: input reading. Actions are defined in `PlayerInputActions.inputactions`.
- `Assets/Game/Content/`: prefabs (named with a `pf_` prefix) and the sprites they use.
- `Assets/Game/Data/`: ScriptableObject definitions.
