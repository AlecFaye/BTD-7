using UnityEngine;

namespace Assets.Game.Presentation.VFX
{
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    public class OrbitingStarsVisual : MonoBehaviour
    {
        private const int PointsPerStar = 5;
        private const int OutlineVertices = PointsPerStar * 2;
        private const int VerticesPerStar = OutlineVertices + 1;
        private const float InnerRadiusRatio = 0.45f;

        [SerializeField, Range(1, 8)] private int _starCount = 4;

        [Tooltip("Distance from a star's centre to its tips, in units.")]
        [SerializeField, Min(0.01f)] private float _starRadius = 0.1f;

        [Tooltip("Width and height of the orbit from its centre, in units. A small height makes it look like a ring around the head.")]
        [SerializeField] private Vector2 _orbitRadius = new(0.4f, 0.12f);

        [Tooltip("Full turns around the head per second.")]
        [SerializeField] private float _orbitsPerSecond = 0.8f;

        [Tooltip("Size of a star at the back of the orbit, as a fraction of its size at the front.")]
        [SerializeField, Range(0f, 1f)] private float _backScale = 0.6f;

        [SerializeField] private Color _color = new(1f, 0.87f, 0.25f, 1f);

        private MeshRenderer _meshRenderer;
        private Mesh _mesh;
        private Vector3[] _vertices;
        private float _turns;

        private void Awake()
        {
            _meshRenderer = GetComponent<MeshRenderer>();
            _meshRenderer.enabled = false;

            _mesh = CreateMesh();
            GetComponent<MeshFilter>().sharedMesh = _mesh;
        }

        private void OnEnable()
        {
            _turns = 0f;
            DrawStars();
            _meshRenderer.enabled = true;
        }

        private void OnDisable()
        {
            _meshRenderer.enabled = false;
        }

        private void OnDestroy()
        {
            Destroy(_mesh);
        }

        private void LateUpdate()
        {
            _turns = Mathf.Repeat(_turns + _orbitsPerSecond * Time.deltaTime, 1f);
            DrawStars();
        }

        private void DrawStars()
        {
            for (int i = 0; i < _starCount; i++)
            {
                float angle = (_turns + (float)i / _starCount) * 2f * Mathf.PI;
                Vector3 center = new(Mathf.Cos(angle) * _orbitRadius.x, Mathf.Sin(angle) * _orbitRadius.y);
                float backness = (Mathf.Sin(angle) + 1f) * 0.5f;
                PlaceStar(i * VerticesPerStar, center, _starRadius * Mathf.Lerp(1f, _backScale, backness));
            }

            _mesh.SetVertices(_vertices);
        }

        private void PlaceStar(int start, Vector3 center, float radius)
        {
            _vertices[start] = center;
            for (int i = 0; i < OutlineVertices; i++)
            {
                float angle = Mathf.PI * 0.5f + i * Mathf.PI / PointsPerStar;
                float distance = i % 2 == 0 ? radius : radius * InnerRadiusRatio;
                _vertices[start + 1 + i] = center + new Vector3(Mathf.Cos(angle), Mathf.Sin(angle)) * distance;
            }
        }

        private Mesh CreateMesh()
        {
            _vertices = new Vector3[_starCount * VerticesPerStar];
            Color[] colors = new Color[_vertices.Length];
            System.Array.Fill(colors, _color);

            int[] triangles = new int[_starCount * OutlineVertices * 3];
            int triangle = 0;
            for (int star = 0; star < _starCount; star++)
            {
                int start = star * VerticesPerStar;
                for (int i = 0; i < OutlineVertices; i++)
                {
                    triangles[triangle++] = start;
                    triangles[triangle++] = start + 1 + (i + 1) % OutlineVertices;
                    triangles[triangle++] = start + 1 + i;
                }
            }

            Mesh mesh = new() { name = "Orbiting Stars" };
            mesh.MarkDynamic();
            mesh.SetVertices(_vertices);
            mesh.SetColors(colors);
            mesh.SetTriangles(triangles, 0);
            mesh.bounds = new Bounds(Vector3.zero, (Vector3)(_orbitRadius + Vector2.one * _starRadius) * 2f);
            return mesh;
        }
    }
}
