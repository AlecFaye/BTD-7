# BTD-7

A 2D tower defense game made in Unity 6 (6000.3) with URP 2D and the Input System package.

## Code style

### Naming

| Kind | Style | Example |
|---|---|---|
| Private and protected fields, including `[SerializeField]` fields | `_` + camelCase | `private float _moveSpeed;` |
| Public fields and properties | PascalCase | `public float MoveSpeed { get; set; }` |
| Methods (any access level) | PascalCase | `public void SetDirection(...)`, `private void Awake()` |
| Classes, structs, interfaces, enums | PascalCase. Interfaces start with `I` | `PlayerMovement`, `IDamageable` |
| Constants | PascalCase | `private const string MoveActionPath = "Player/Move";` |
| Parameters and local variables | camelCase | `Vector2 direction` |
| Events | PascalCase, named `On...` | `public event EventHandler<Vector2> OnSelected;` |

Prefix private and protected fields with just `_` (`_moveSpeed`). Never use `m_` (not `m_moveSpeed`).

```csharp
public void SetDirection(Vector2 direction)
{
    _direction = Vector2.ClampMagnitude(direction, 1f);
}
```

Don't name a field after a member that `MonoBehaviour` or `Component` already has, such as `rigidbody`, `collider`, `renderer`, `camera`, `transform` or `name`. Use something like `_body` or `_spriteRenderer` instead.

### File and folder names

Never put spaces in file or folder names. Use PascalCase, and separate the prefix and any variant with underscores, without parentheses:

| Instead of | Use |
|---|---|
| `so_Projectile (AOE).asset` | `so_Projectile_AOE.asset` |
| `pf_UIScreen (Tower Info).prefab` | `pf_UIScreen_TowerInfo.prefab` |
| `so_Hit_SingleTargetDamage 10.asset` | `so_Hit_SingleTargetDamage_10.asset` |

Prefabs start with `pf_`, ScriptableObject assets with `so_` and sprites with `spr_`.

When renaming an asset, rename it in the Unity Editor, or move its `.meta` file along with it so its GUID and every reference to it survive. Leave `Assets/TextMesh Pro/` as it is: it is an imported package that loads some of its files by path.

### Renaming serialized fields

Unity stores `[SerializeField]` and public fields by name in scenes, prefabs and ScriptableObjects. Renaming one in code loses its saved value everywhere unless you keep the old name with `[FormerlySerializedAs]`:

```csharp
using UnityEngine.Serialization;

[FormerlySerializedAs("moveSpeed")]
[SerializeField] private float _moveSpeed = 5f;
```

Some code in the repo still has private fields without the `_` prefix. When renaming those fields, add `[FormerlySerializedAs]` so no scene or prefab loses its values.

### Meta files

Never create or edit `.meta` files by hand. Write only the script or asset and let the Unity Editor generate its `.meta` and GUID. Hand-written GUIDs can clash with the one Unity already assigned and cause "Internal error - unexpected guid mismatch". To put a new script on a prefab or in a scene, add the component in the Inspector, or wait until Unity has generated the `.meta` and use the GUID from it.

### Structure

- Namespaces follow the folder path: `Assets/Game/Player/PlayerMovement.cs` → `namespace Assets.Game.Player`.
- One `MonoBehaviour` per file, and the file name matches the class name.
- Prefer `[SerializeField] private` fields over public fields for Inspector references. Expose read access through a property when other code needs it.
- Keep input, logic and visuals in separate components. For example, the player is `PlayerMoveInput` (reads input), `PlayerMovement` (moves a `Rigidbody2D` and knows nothing about input) and `PlayerController` (connects the two).

### Comments

- Don't write comments by default. Clear names should explain what the code does.
- No XML doc comments (`/// <summary>`) on classes, methods, fields or properties.
- Only comment logic that is genuinely surprising or complex, such as a Unity quirk, a non-obvious workaround or tricky math. Keep it to one short line explaining *why*, not *what*.
- `[Tooltip]` attributes are fine on serialized fields, since they show in the Inspector.

## Project layout

- `Assets/Game/Core/`: shared systems (event bus, pooling, registry, resource systems, targeting).
- `Assets/Game/<Feature>/`: feature code (`Tower`, `Projectile`, `Enemy`, `Player`, `UI`, `Presentation`).
- `Assets/Game/Platform/Inputs/`: input reading. Actions are defined in `PlayerInputActions.inputactions`.
- `Assets/Game/Content/`: prefabs (named with a `pf_` prefix) and the sprites they use.
- `Assets/Game/Data/`: ScriptableObject definitions.
