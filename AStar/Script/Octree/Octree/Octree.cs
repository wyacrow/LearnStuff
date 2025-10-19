using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
namespace Octrees
{
    public class Octree
    {
        public OctreeNode root;
        public Bounds bounds;
        public Graph graph;
        List<OctreeNode> emptyLeaves = new();
        public Octree(GameObject[] objects, float minNodeSize, Graph graph)
        {
            this.graph = graph;
            CalculateBounds(objects);
            CreateTree(objects, minNodeSize);
            GetEmptyLeaves(root);
            GetEdges();
            Debug.Log(graph.edges.Count);
        }

        void CreateTree(GameObject[] worldObject, float minNodeSize)
        {
            root = new OctreeNode(bounds, minNodeSize);
            foreach (var obj in worldObject)
            {
                root.Divide(obj);
            }
        }

        void GetEdges()
        {
            foreach (var node in emptyLeaves)
            {
                foreach (var otherNode in emptyLeaves)
                {
                    if (node.bounds.Intersects(otherNode.bounds))
                    {
                        graph.AddEdge(node, otherNode);
                    }
                }
            }
        }
        void GetEmptyLeaves(OctreeNode node)
        {
            if (node.IsLeaf && node.objects.Count == 0)
            {
                emptyLeaves.Add(node);
                graph.AddNode(node);
                return;
            }

            if (node.childNodes == null) return;

            foreach (OctreeNode child in node.childNodes)
            {
                GetEmptyLeaves(child);
            }

            for (int i = 0; i < node.childNodes.Length; i++)
            {
                for (int j = i + 1; j < node.childNodes.Length; j++)
                {
                    graph.AddEdge(node.childNodes[i], node.childNodes[j]);
                }
            }
        }

        void CalculateBounds(GameObject[] worldObjects)
        {
            foreach (var obj in worldObjects)
            {
                bounds.Encapsulate(obj.GetComponent<Collider>().bounds);
            }
            Vector3 size = Vector3.one * Mathf.Max(bounds.size.x, bounds.size.y, bounds.size.z) * 0.6f;
            bounds.SetMinMax(bounds.center - size, bounds.center + size);
        }

        public List<OctreeNode> GetIntersectNodes(Bounds bounds)
        {
            if (bounds == null || root == null) return null;
            List<OctreeNode> nodes = new List<OctreeNode>();
            ChildIntersection(nodes, root, bounds);
            return nodes;
        }

        void ChildIntersection(List<OctreeNode> nodeList, OctreeNode root, Bounds bounds)
        {
            if (root == null)
                return;
            if (root.bounds.Intersects(bounds))
            {
                if (root.IsLeaf)
                {
                    nodeList.Add(root);
                    return;
                }
                foreach (var childNode in root.childNodes)
                {
                    ChildIntersection(nodeList, childNode, bounds);
                }
            }
            //另一种写法:先加入,后在子节点部分加入判断决定是否执行
        }
    }


}