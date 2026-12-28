using UnityEngine;

namespace PatangLife.Environment
{
    /// <summary>
    /// Creates a simple placeholder countryside layout from Unity primitives.
    /// Replace these primitives with authored meshes, materials and terrain later.
    /// </summary>
    public sealed class RuralFieldPrototypeBuilder : MonoBehaviour
    {
        [SerializeField] private int treeCount = 18;
        [SerializeField] private int houseCount = 3;
        [SerializeField] private int randomSeed = 2412;
        [SerializeField] private Vector2 fieldSize = new Vector2(180f, 180f);

        private void Start()
        {
            Build();
        }

        [ContextMenu("Build Prototype Field")]
        public void Build()
        {
            Random.InitState(randomSeed);
            CreatePrimitive("Field Ground", PrimitiveType.Plane, new Vector3(0f, -0.1f, 0f),
                new Vector3(fieldSize.x / 10f, 1f, fieldSize.y / 10f), new Color(0.48f, 0.58f, 0.28f));

            CreatePrimitive("Dirt Road", PrimitiveType.Cube, new Vector3(0f, 0.02f, -42f),
                new Vector3(180f, 0.12f, 7f), new Color(0.43f, 0.32f, 0.2f));

            for (int i = 0; i < treeCount; i++)
            {
                float x = Random.Range(-82f, 82f);
                float z = Random.Range(-25f, 82f);
                if (Mathf.Abs(z + 42f) < 7f) z += 12f;
                CreateTree(new Vector3(x, 0f, z), i);
            }

            for (int i = 0; i < houseCount; i++)
            {
                float x = -65f + i * 62f;
                CreateHouse(new Vector3(x, 0f, 65f + (i % 2) * 8f), i);
            }

            CreateCarPlaceholder(new Vector3(7f, 0f, -32f));
        }

        private void CreateTree(Vector3 position, int index)
        {
            GameObject root = new GameObject("Tree Placeholder " + index);
            root.transform.SetParent(transform, true);
            root.transform.position = position;
            CreatePrimitive("Trunk", PrimitiveType.Cylinder, position + Vector3.up * 2f,
                new Vector3(0.45f, 2f, 0.45f), new Color(0.28f, 0.17f, 0.09f), root.transform);
            CreatePrimitive("Canopy", PrimitiveType.Sphere, position + Vector3.up * 4.6f,
                new Vector3(3.5f, 4.2f, 3.5f), new Color(0.18f, 0.36f, 0.15f), root.transform);
        }

        private void CreateHouse(Vector3 position, int index)
        {
            GameObject root = new GameObject("Village House Placeholder " + index);
            root.transform.SetParent(transform, true);
            root.transform.position = position;
            CreatePrimitive("Walls", PrimitiveType.Cube, position + new Vector3(0f, 1.7f, 0f),
                new Vector3(9f, 3.4f, 7f), new Color(0.72f, 0.58f, 0.39f), root.transform);
            CreatePrimitive("Roof", PrimitiveType.Cube, position + new Vector3(0f, 3.65f, 0f),
                new Vector3(10f, 0.7f, 8f), new Color(0.34f, 0.2f, 0.13f), root.transform);
        }

        private void CreateCarPlaceholder(Vector3 position)
        {
            GameObject root = new GameObject("Parked Car Placeholder");
            root.transform.SetParent(transform, true);
            root.transform.position = position;
            CreatePrimitive("Body", PrimitiveType.Cube, position + new Vector3(0f, 1f, 0f),
                new Vector3(4.6f, 1.2f, 8f), new Color(0.16f, 0.24f, 0.32f), root.transform);
            CreatePrimitive("Cabin", PrimitiveType.Cube, position + new Vector3(0f, 2f, 0.3f),
                new Vector3(3.7f, 1.2f, 3.8f), new Color(0.22f, 0.34f, 0.43f), root.transform);
        }

        private GameObject CreatePrimitive(string objectName, PrimitiveType type, Vector3 position,
            Vector3 scale, Color color, Transform parent = null)
        {
            GameObject item = GameObject.CreatePrimitive(type);
            item.name = objectName;
            item.transform.position = position;
            item.transform.localScale = scale;
            if (parent != null) item.transform.SetParent(parent, true);
            Renderer renderer = item.GetComponent<Renderer>();
            if (renderer != null)
            {
                Material material = new Material(Shader.Find("Standard"));
                material.color = color;
                renderer.material = material;
            }
            return item;
        }
    }
}
