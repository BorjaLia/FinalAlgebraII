using System.Collections.Generic;
using UnityEngine;


namespace SpatialPartitioning
{
    public class TreeNode
    {
        private static readonly float[] AxisSplit = { -1f, 1f };
        private static readonly float[] AxisFlat = { 0f };
        public AABB NodeBounds { get; protected set; }
        public int Depth { get; protected set; }
        public int MaxElements { get; protected set; }
        //public int MaxDepth { get; protected set; }
        public bool IsLeaf { get; protected set; }

        public List<ITreeElement> Elements { get; protected set; }
        public TreeNode[] Children { get; protected set; }

        public float CenterToVertexDistance { get; protected set; }
        public bool IsQuadtree { get; protected set; }

        public TreeNode(AABB bounds, int depth, int maxElements)
        {
            NodeBounds = bounds;
            Depth = depth;
            MaxElements = maxElements;
            IsLeaf = true;
            Elements = new List<ITreeElement>();

            IsQuadtree = bounds.Extents.x == 0f || bounds.Extents.y == 0f || bounds.Extents.z == 0f;
            CenterToVertexDistance = bounds.Extents.magnitude;
        }

        public bool Insert(ITreeElement element)
        {
            if (!NodeBounds.Contains(element.Center)) return false;

            if (!IsLeaf) return InsertIntoChild(element);

            Elements.Add(element);
            if (Elements.Count > MaxElements)
            {
                Subdivide();
            }

            return true;
        }

        private bool InsertIntoChild(ITreeElement element)
        {
            foreach (var child in Children)
            {
                if (child.Insert(element)) return true;
            }

            return false;
        }

        public void Subdivide()
        {
            IsLeaf = false;
            CreateChildren();

            foreach (var element in Elements)
            {
                InsertIntoChild(element);
            }

            Elements.Clear();
        }
        public void Prune() => PruneRecursive();

        public void ClearElementsRecursive()
        {
            if (IsLeaf)
            {
                Elements.Clear();
                return;
            }

            if (Children == null) return;

            foreach (var child in Children)
            {
                child.ClearElementsRecursive();
            }
        }

        public void GetIntersectingNodes(AABB searchBounds, ref List<TreeNode> resultsBuffer)
        {
            if (!NodeBounds.Intersects(searchBounds)) return;

            if (IsLeaf)
            {
                resultsBuffer.Add(this);
                return;
            }

            if (Children == null) return;

            foreach (var child in Children)
            {
                child.GetIntersectingNodes(searchBounds, ref resultsBuffer);
            }
        }

        public TreeNode GetLeafContainingRecursive(Vector3 position)
        {
            if (IsLeaf) return this;
            if (Children == null) return null;

            foreach (var child in Children)
            {
                if (child.NodeBounds.Contains(position))
                {
                    return child.GetLeafContainingRecursive(position);
                }
            }

            return null;
        }

        public void GetActiveLeavesRecursive(List<TreeNode> resultList)
        {
            if (IsLeaf)
            {
                if (Elements.Count > 0) resultList.Add(this);
                return;
            }

            if (Children == null) return;

            foreach (var child in Children)
            {
                child.GetActiveLeavesRecursive(resultList);
            }
        }

        private void CreateChildren()
        {
            Vector3 childExtents = NodeBounds.Extents * 0.5f;
            float[] xDirs = NodeBounds.Extents.x == 0f ? AxisFlat : AxisSplit;
            float[] yDirs = NodeBounds.Extents.y == 0f ? AxisFlat : AxisSplit;
            float[] zDirs = NodeBounds.Extents.z == 0f ? AxisFlat : AxisSplit;

            Children = new TreeNode[IsQuadtree ? 4 : 8];
            int index = 0;

            foreach (float x in xDirs)
                foreach (float y in yDirs)
                    foreach (float z in zDirs)
                    {
                        Vector3 offset = new Vector3(x * childExtents.x, y * childExtents.y, z * childExtents.z);
                        Children[index++] = new TreeNode(new AABB(NodeBounds.Center + offset, childExtents), Depth + 1, MaxElements);
                    }
        }

        private int PruneRecursive()
        {
            if (IsLeaf || Children == null) return Elements.Count;

            int totalElements = 0;
            bool canCollapse = true;

            foreach (var child in Children)
            {
                int childCount = child.PruneRecursive();
                if (childCount < 0) canCollapse = false;
                else totalElements += childCount;
            }

            if (!canCollapse || totalElements > MaxElements) return -1;

            Collapse();
            return Elements.Count;
        }

        private void Collapse()
        {
            Elements.Clear();

            foreach (var child in Children)
            {
                Elements.AddRange(child.Elements);
            }

            Children = null;
            IsLeaf = true;
        }
    }
}