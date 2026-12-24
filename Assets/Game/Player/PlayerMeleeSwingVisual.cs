using UnityEngine;

namespace Assets.Game.Player
{
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    public class PlayerMeleeSwingVisual : MonoBehaviour
    {
        private const int SegmentCount = 24;
        private const float HeadArrivalTime = 0.6f;
        private const float TailStartTime = 0.25f;

        [Tooltip("Leave empty to use the PlayerMeleeAttack on this object or a parent.")]
        [SerializeField] private PlayerMeleeAttack _meleeAttack;

        [Tooltip("Seconds the swing takes to sweep across and fade out.")]
        [SerializeField, Min(0.01f)] private float _duration = 0.2f;

        [Tooltip("How wide the swing is, in degrees, centred on the attack direction.")]
        [SerializeField, Range(10f, 360f)] private float _arcAngle = 130f;

        [Tooltip("Thickness of the arc at its widest point, as a fraction of the attack's reach.")]
        [SerializeField, Range(0.05f, 1f)] private float _thickness = 0.45f;

        [SerializeField] private Color _color = new(0.9f, 0.97f, 1f, 0.9f);

        private readonly Vector3[] _vertices = new Vector3[(SegmentCount + 1) * 2];
        private readonly Color[] _colors = new Color[(SegmentCount + 1) * 2];

        private MeshRenderer _meshRenderer;
        private Mesh _mesh;
        private float _elapsed;

        private void Awake()
        {
            _meshRenderer = GetComponent<MeshRenderer>();
            _meshRenderer.enabled = false;

            if (_meleeAttack == null)
                _meleeAttack = GetComponentInParent<PlayerMeleeAttack>();

            if (_meleeAttack == null)
            {
                Debug.LogError($"{nameof(PlayerMeleeSwingVisual)}: needs a {nameof(PlayerMeleeAttack)} on this object or a parent.", this);
                enabled = false;
                return;
            }

            _mesh = CreateMesh();
            GetComponent<MeshFilter>().sharedMesh = _mesh;
        }

        private void OnEnable()
        {
            if (_meleeAttack != null)
                _meleeAttack.OnAttacked += MeleeAttack_OnAttacked;
        }

        private void OnDisable()
        {
            if (_meleeAttack != null)
                _meleeAttack.OnAttacked -= MeleeAttack_OnAttacked;

            _meshRenderer.enabled = false;
        }

        private void OnDestroy()
        {
            Destroy(_mesh);
        }

        private void LateUpdate()
        {
            if (!_meshRenderer.enabled)
                return;

            _elapsed += Time.deltaTime;
            if (_elapsed >= _duration)
                _meshRenderer.enabled = false;
            else
                DrawSwing(_elapsed / _duration);
        }

        private void MeleeAttack_OnAttacked(object sender, Vector2 direction)
        {
            transform.rotation = Quaternion.Euler(0f, 0f, Vector2.SignedAngle(Vector2.right, direction));
            _mesh.bounds = new Bounds(Vector3.zero, Vector3.one * (_meleeAttack.Reach * 2f));
            _elapsed = 0f;
            DrawSwing(0f);
            _meshRenderer.enabled = true;
        }

        private void DrawSwing(float progress)
        {
            float head = 1f - Mathf.Pow(1f - Mathf.Clamp01(progress / HeadArrivalTime), 3f);
            float tail = Mathf.Pow(Mathf.InverseLerp(TailStartTime, 1f, progress), 2f);
            float outerRadius = _meleeAttack.Reach;
            float fade = 1f - progress * progress;

            for (int i = 0; i <= SegmentCount; i++)
            {
                float alongBlade = (float)i / SegmentCount;
                float angle = Mathf.Lerp(0.5f, -0.5f, Mathf.Lerp(tail, head, alongBlade)) * _arcAngle * Mathf.Deg2Rad;
                Vector3 direction = new(Mathf.Cos(angle), Mathf.Sin(angle));

                // Squaring moves the thickest point towards the leading edge while both tips stay pointed.
                float taper = Mathf.Sin(alongBlade * alongBlade * Mathf.PI);
                float innerRadius = outerRadius * (1f - _thickness * taper);

                Color outerColor = _color;
                outerColor.a *= alongBlade * fade;
                Color innerColor = outerColor;
                innerColor.a *= 0.25f;

                _vertices[i * 2] = direction * outerRadius;
                _vertices[i * 2 + 1] = direction * innerRadius;
                _colors[i * 2] = outerColor;
                _colors[i * 2 + 1] = innerColor;
            }

            _mesh.SetVertices(_vertices);
            _mesh.SetColors(_colors);
        }

        private Mesh CreateMesh()
        {
            Mesh mesh = new() { name = "Melee Swing" };
            mesh.MarkDynamic();
            mesh.SetVertices(_vertices);

            int[] triangles = new int[SegmentCount * 6];
            for (int i = 0; i < SegmentCount; i++)
            {
                int vertex = i * 2;
                int triangle = i * 6;
                triangles[triangle] = vertex;
                triangles[triangle + 1] = vertex + 2;
                triangles[triangle + 2] = vertex + 1;
                triangles[triangle + 3] = vertex + 1;
                triangles[triangle + 4] = vertex + 2;
                triangles[triangle + 5] = vertex + 3;
            }

            mesh.SetTriangles(triangles, 0);
            return mesh;
        }
    }
}
