using System.Collections.Generic;
using UnityEngine;

namespace SpatialPartitioning
{
    public class TreeSpawnerManager : MonoBehaviour
    {
        [Header("Tree Settings")]
        public Vector3 worldSize = new Vector3(100, 100, 100);
        public int maxElementsPerNode = 4;
        public int maxTreeDepth = 5;

        [Header("Visual Prefabs")]
        public NodeVisualizer quadrantPrefab;
        public int maxVisualDepth = 3;
        public int initialVisualPoolSize;

        [Header("Entities")]
        public GameObject[] objectPrefabs;
        public int spawnAmount = 10;

        private Tree macroTree;
        private Dictionary<TreeNode, NodeVisualizer> nodeViewLookup = new Dictionary<TreeNode, NodeVisualizer>();
        private ComponentPool<NodeVisualizer> nodePool;
        private Transform macroTreeRootTransform;

        private void Awake()
        {
            ServiceLocator.Register(this);
            initialVisualPoolSize = spawnAmount;
        }

        private void Start()
        {
            AABB worldBounds = new AABB(Vector3.zero, worldSize / 2f);
            macroTree = new Tree(worldBounds, maxElementsPerNode, maxTreeDepth);

            GameObject rootObj = new GameObject("MacroTree_Root");
            rootObj.transform.SetParent(transform);
            macroTreeRootTransform = rootObj.transform;

            nodePool = new ComponentPool<NodeVisualizer>(quadrantPrefab, initialVisualPoolSize, transform);

            TreeCollisionManager collisionManager = ServiceLocator.Get<TreeCollisionManager>();
            collisionManager.WorldTree = macroTree;

            SpawnEntities(collisionManager);
            SyncVisualTree();
            InitialReparent(collisionManager);
        }

        private void SpawnEntities(TreeCollisionManager collisionManager)
        {
            if (objectPrefabs == null || objectPrefabs.Length == 0) return;

            for (int i = 0; i < spawnAmount; i++)
            {
                GameObject prefab = objectPrefabs[Random.Range(0, objectPrefabs.Length)];
                Vector3 randomPosition = new Vector3(
                    Random.Range(-worldSize.x / 2f, worldSize.x / 2f),
                    Random.Range(-worldSize.y / 2f, worldSize.y / 2f),
                    Random.Range(-worldSize.z / 2f, worldSize.z / 2f)
                );

                GameObject spawnedEntity = Instantiate(prefab, randomPosition, Quaternion.identity);
                spawnedEntity.name = $"Entity_{i}";

                if (spawnedEntity.TryGetComponent(out MeshTriangleTreeManager treeManager))
                {
                    collisionManager.RegisterElement(treeManager);
                    macroTree.Insert(new ObjectElement(treeManager, treeManager.GetWorldAABB()));
                }
            }
        }

        public void SyncVisualTree()
        {
            if (macroTree != null && macroTree.RootNode != null)
            {
                EnsureVisuals(macroTree.RootNode, macroTreeRootTransform, 0);
            }
        }

        private void EnsureVisuals(TreeNode logicalNode, Transform parentTransform, int currentDepth)
        {
            if (currentDepth > maxVisualDepth || logicalNode == null) return;

            if (!nodeViewLookup.TryGetValue(logicalNode, out NodeVisualizer currentView))
            {
                currentView = nodePool.Get();
                currentView.gameObject.name = $"Quadrant_Depth_{currentDepth}";
                currentView.Initialize(logicalNode, parentTransform);
                nodeViewLookup.Add(logicalNode, currentView);
            }

            if (logicalNode.IsLeaf && currentView.transform.childCount > 0)
            {
                for (int i = currentView.transform.childCount - 1; i >= 0; i--)
                {
                    Transform child = currentView.transform.GetChild(i);
                    if (child.TryGetComponent(out NodeVisualizer childView))
                    {
                        ReleaseVisualSubtree(childView, currentView.transform);
                    }
                }
            }
            else if (!logicalNode.IsLeaf && logicalNode.Children != null)
            {
                foreach (var childNode in logicalNode.Children)
                {
                    EnsureVisuals(childNode, currentView.transform, currentDepth + 1);
                }
            }
        }

        private void ReleaseVisualSubtree(NodeVisualizer viewToRelease, Transform safeParent)
        {
            for (int i = viewToRelease.transform.childCount - 1; i >= 0; i--)
            {
                Transform child = viewToRelease.transform.GetChild(i);

                if (child.TryGetComponent(out NodeVisualizer childView))
                {
                    ReleaseVisualSubtree(childView, safeParent);
                }
                else
                {
                    child.SetParent(safeParent, true);
                }
            }

            if (viewToRelease.LogicalNode != null)
            {
                nodeViewLookup.Remove(viewToRelease.LogicalNode);
            }

            nodePool.Return(viewToRelease);
        }

        private void DestroyVisualSubtree(NodeVisualizer viewToDestroy, Transform safeParent)
        {
            for (int i = viewToDestroy.transform.childCount - 1; i >= 0; i--)
            {
                Transform child = viewToDestroy.transform.GetChild(i);
                NodeVisualizer childView = child.GetComponent<NodeVisualizer>();

                if (childView != null)
                {
                    DestroyVisualSubtree(childView, safeParent);
                }
                else
                {
                    child.SetParent(safeParent, true);
                }
            }

            if (viewToDestroy.LogicalNode != null)
            {
                nodeViewLookup.Remove(viewToDestroy.LogicalNode);
            }

            Destroy(viewToDestroy.gameObject);
        }

        private void InitialReparent(TreeCollisionManager collisionManager)
        {
            foreach (var element in collisionManager.ActiveElements)
            {
                TreeNode leafNode = macroTree.GetLeafContaining(element.GetWorldAABB().Center);
                if (leafNode == null) continue;

                NodeVisualizer view = GetViewForNode(leafNode);
                if (view != null && element.transform.parent != view.transform)
                {
                    element.transform.SetParent(view.transform, true);
                }
            }
        }

        public NodeVisualizer GetViewForNode(TreeNode node)
        {
            nodeViewLookup.TryGetValue(node, out NodeVisualizer view);
            return view;
        }
    }
}