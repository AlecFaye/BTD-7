using UnityEngine;

namespace Assets.Game.Presentation.VFX
{
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    public class DangerZoneVisual : MonoBehaviour
    {
        private const int SegmentCount = 48;
        private const int VerticesPerRing = (SegmentCount + 1) * 2;
        private const int RingCount = 3;

        [Tooltip("Colour of the whole zone while it is a warning.")]
        [SerializeField] private Color _zoneColor = new(1f, 0.15f, 0.1f, 0.2f);

        [Tooltip("Colour that fills the zone outwards. It reaches the edge when the attack lands.")]
        [SerializeField] private Color _fillColor = new(1f, 0.15f, 0.1f, 0.35f);

        [SerializeField] private Color _outlineColor = new(1f, 0.25f, 0.15f, 0.9f);

        [Tooltip("Width of the outline, in units.")]
        [SerializeField, Min(0f)] private float _outlineWidth = 0.06f;

        [Header("Explosion")]
        [SerializeField] private Color _explosionColor = new(1f, 0.7f, 0.25f, 0.9f);

        [Tooltip("Seconds the explosion takes to fade out.")]
        [SerializeField, Min(0.01f)] private float _explosionDuration = 0.35f;

        [Tooltip("How far past the zone the shockwave travels, as a fraction of its radius.")]
        [SerializeField, Min(0f)] private float _shockwaveOvershoot = 0.25f;

        private readonly Vector3[] _vertices = new Vector3[VerticesPerRing * RingCount];
        private readonly Color[] _colors = new Color[VerticesPerRing * RingCount];

        private MeshRenderer _meshRenderer;
        private Mesh _mesh;
        private Vector3 _center;
        private float _radius;
        private float _duration;
        private float _elapsed;
        private bool _isExploding;

        private void Awake()
        {
            _meshRenderer = GetComponent<MeshRenderer>();
            _meshRenderer.enabled = false;

            _mesh = CreateMesh();
            GetComponent<MeshFilter>().sharedMesh = _mesh;
        }

        private void OnDisable()
        {
            Hide();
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
            if (_isExploding && _elapsed >= _duration)
                Hide();
            else
                Draw();
        }

        public void Show(Vector2 center, float radius, float duration)
        {
            _center = new Vector3(center.x, center.y, transform.position.z);
            _radius = radius;
            _mesh.bounds = new Bounds(Vector3.zero, Vector3.one * (radius * (1f + _shockwaveOvershoot) * 2f));
            Begin(duration, false);
        }

        public void Explode()
        {
            Begin(_explosionDuration, true);
        }

        public void Hide()
        {
            _meshRenderer.enabled = false;
        }

        private void Begin(float duration, bool isExploding)
        {
            _duration = duration;
            _isExploding = isExploding;
            _elapsed = 0f;
            Draw();
            _meshRenderer.enabled = true;
        }

        private void Draw()
        {
            // The zone stays where it was placed even if the enemy it belongs to is pushed.
            transform.SetPositionAndRotation(_center, Quaternion.identity);

            float progress = Mathf.Clamp01(_elapsed / _duration);
            if (_isExploding)
                DrawExplosion(progress);
            else
                DrawWarning(progress);

            _mesh.SetVertices(_vertices);
            _mesh.SetColors(_colors);
        }

        private void DrawWarning(float progress)
        {
            SetRing(0, 0f, _radius, _zoneColor, _zoneColor);
            SetRing(1, 0f, _radius * progress, _fillColor, _fillColor);
            SetRing(2, Mathf.Max(0f, _radius - _outlineWidth), _radius, _outlineColor, _outlineColor);
        }

        private void DrawExplosion(float progress)
        {
            float expansion = 1f - Mathf.Pow(1f - progress, 3f);
            float waveRadius = _radius * Mathf.Lerp(0.3f, 1f + _shockwaveOvershoot, expansion);

            Color flash = WithFade(_explosionColor, (1f - progress) * (1f - progress));
            Color wave = WithFade(_explosionColor, 1f - progress);

            SetRing(0, 0f, _radius, flash, WithFade(flash, 0.4f));
            SetRing(1, waveRadius * 0.7f, waveRadius, Color.clear, wave);
            SetRing(2, 0f, 0f, Color.clear, Color.clear);
        }

        private void SetRing(int ring, float innerRadius, float outerRadius, Color innerColor, Color outerColor)
        {
            int start = ring * VerticesPerRing;
            for (int i = 0; i <= SegmentCount; i++)
            {
                float angle = i * 2f * Mathf.PI / SegmentCount;
                Vector3 direction = new(Mathf.Cos(angle), Mathf.Sin(angle));

                int vertex = start + i * 2;
                _vertices[vertex] = direction * outerRadius;
                _vertices[vertex + 1] = direction * innerRadius;
                _colors[vertex] = outerColor;
                _colors[vertex + 1] = innerColor;
            }
        }

        private static Color WithFade(Color color, float fade)
        {
            color.a *= fade;
            return color;
        }

        private Mesh CreateMesh()
        {
            Mesh mesh = new() { name = "Danger Zone" };
            mesh.MarkDynamic();
            mesh.SetVertices(_vertices);

            int[] triangles = new int[SegmentCount * RingCount * 6];
            int triangle = 0;
            for (int ring = 0; ring < RingCount; ring++)
            {
                for (int i = 0; i < SegmentCount; i++)
                {
                    int vertex = ring * VerticesPerRing + i * 2;
                    triangles[triangle++] = vertex;
                    triangles[triangle++] = vertex + 1;
                    triangles[triangle++] = vertex + 2;
                    triangles[triangle++] = vertex + 1;
                    triangles[triangle++] = vertex + 3;
                    triangles[triangle++] = vertex + 2;
                }
            }

            mesh.SetTriangles(triangles, 0);
            return mesh;
        }
    }
}
