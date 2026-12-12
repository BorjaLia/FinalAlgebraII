using UnityEngine;

namespace SpatialPartitioning
{
    public class NodeVisualizer : MonoBehaviour, IPoolObject
    {
        [Header("Visual States")]
        [SerializeField] private MeshRenderer meshRenderer;
        [SerializeField] private Material idleMaterial;
        [SerializeField] private Material updatingMaterial;
        [SerializeField] private Material collidingMaterial;

        [SerializeField] private float defaultHighlightDuration = 0.5f;
        [SerializeField] private float minVisualThickness = 0.1f;

        public TreeNode LogicalNode { get; private set; }

        private float highlightTimer = 0f;
        private Material pendingMaterial = null;

        public void OnSpawn()
        {
            if (meshRenderer == null) meshRenderer = GetComponent<MeshRenderer>();
            ResetVisualState();
        }

        public void OnDespawn()
        {
            LogicalNode = null;
            ResetVisualState();
        }

        public void Initialize(TreeNode logicalNode, Transform parentTransform)
        {
            LogicalNode = logicalNode;
            ResetVisualState();

            transform.SetParent(null);
            transform.position = logicalNode.NodeBounds.Center;
            transform.rotation = Quaternion.identity;

            Vector3 logicalScale = logicalNode.NodeBounds.Extents * 2f;
            transform.localScale = new Vector3(
                Mathf.Max(logicalScale.x, minVisualThickness),
                Mathf.Max(logicalScale.y, minVisualThickness),
                Mathf.Max(logicalScale.z, minVisualThickness)
            );

            transform.SetParent(parentTransform, true);
        }

        private void Update()
        {
            if (highlightTimer <= 0f) return;

            highlightTimer -= Time.deltaTime;

            if (highlightTimer <= 0f && pendingMaterial != null)
            {
                meshRenderer.sharedMaterial = pendingMaterial;
                pendingMaterial = null;
            }
        }

        private void ResetVisualState()
        {
            highlightTimer = 0f;
            pendingMaterial = null;
            if (meshRenderer != null) meshRenderer.sharedMaterial = idleMaterial;
        }

        public void SetIdle()
        {
            if (highlightTimer > 0f) pendingMaterial = idleMaterial;
            else meshRenderer.sharedMaterial = idleMaterial;
        }

        public void SetColliding()
        {
            if (highlightTimer > 0f) pendingMaterial = collidingMaterial;
            else meshRenderer.sharedMaterial = collidingMaterial;
        }

        public void SetUpdating(float customDuration = -1f)
        {
            meshRenderer.sharedMaterial = updatingMaterial;
            highlightTimer = customDuration > 0f ? customDuration : defaultHighlightDuration;
            pendingMaterial = null;
        }
    }
}