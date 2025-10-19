using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Octrees
{
    public class Node
    {
        static int nextId;
        public readonly int id;
        public float f, g, h;
        public Node from;
        public OctreeNode octreeNode;
        public List<Edge> edges = new();
        public Node(OctreeNode octreeNode)
        {
            this.id = nextId++;
            this.octreeNode = octreeNode;
        }
        public override bool Equals(object obj) => obj is Node other && id == other.id;
        public override int GetHashCode() => id.GetHashCode();
    }
    public class Edge
    {
        public readonly Node a, b;
        public Edge(Node a, Node b)
        {
            this.a = a;
            this.b = b;
        }

        public override bool Equals(object obj)
        {
            return obj is Edge other && ((a == other.a && b == other.b) || (a == other.b && b == other.a));
        }

        public override int GetHashCode() => a.GetHashCode() ^ b.GetHashCode();
    }
    public class Graph
    {
        public readonly Dictionary<OctreeNode, Node> nodes = new();
        public readonly HashSet<Edge> edges = new();
        List<Node> pathList = new();
        public int maxInterationCount = 100;
        public int GetPathLength() => pathList.Count;
        public OctreeNode GetPathNode(int index)
        {
            if (index < 0 || index > pathList.Count)
            {
                return null;
            }
            return pathList[index].octreeNode;
        }
        public bool AStar(OctreeNode stNode, OctreeNode edNode)
        {
            pathList.Clear();
            Node startNode = FindNode(stNode);
            Node endNode = FindNode(edNode);

            if (startNode == null || endNode == null)
            {
                Debug.Log("Wrong!");
                return false;
            }

            SortedSet<Node> openSet = new(new NodeCompare());
            HashSet<Node> closedSet = new();
            int iterationCount = 0;

            startNode.g = 0;
            startNode.h = Heuristic(startNode, endNode);
            startNode.f = startNode.g + startNode.h;
            startNode.from = null;
            openSet.Add(startNode);

            while (openSet.Count > 0)
            {
                if (++iterationCount > maxInterationCount)
                {
                    Debug.LogError("exceed the max interation count");
                    return false;
                }
                Node currenNode = openSet.Min;
                openSet.Remove(currenNode);

                if (currenNode.Equals(endNode))
                {
                    ReconstructPath(currenNode);
                    return true;
                }

                closedSet.Add(currenNode);

                for (int i = 0; i < currenNode.edges.Count; i++)
                {
                    Node neighborNode = currenNode.edges[i].a == currenNode ? currenNode.edges[i].b : currenNode.edges[i].a;

                    if (closedSet.Contains(neighborNode)) continue;

                    float tentative_gScore = currenNode.g + Heuristic(currenNode, neighborNode);

                    if (tentative_gScore < neighborNode.g || !openSet.Contains(neighborNode))
                    {
                        neighborNode.g = tentative_gScore;
                        neighborNode.h = Heuristic(neighborNode, endNode);
                        neighborNode.f = neighborNode.g + neighborNode.h;
                        neighborNode.from = currenNode;
                        openSet.Add(neighborNode);
                    }
                }
            }

            Debug.Log("No Path found");
            return false;
        }

        void ReconstructPath(Node lastNode)
        {
            //获取所有前继节点
            while (lastNode != null)
            {
                pathList.Insert(0, lastNode);
                lastNode = lastNode.from;
            }
            Debug.Log("Path successfully constructed");
        }

        float Heuristic(Node a, Node b )=>  (a.octreeNode.bounds.center - b.octreeNode.bounds.center).sqrMagnitude;

        public class NodeCompare : IComparer<Node>
        {
            public int Compare(Node a, Node b)
            {
                if (a == null || b == null) return 0;

                int compare = a.f.CompareTo(b.f);
                if (compare == 0)
                {
                    return a.id.CompareTo(b.id);
                }
                return compare;
            }
        }
        public void AddNode(OctreeNode octreeNode)
        {
            if (!nodes.ContainsKey(octreeNode))
            {
                nodes.Add(octreeNode, new Node(octreeNode));
            }
        }

        public void AddEdge(OctreeNode a, OctreeNode b)
        {
            Node nodeA = FindNode(a);
            Node nodeB = FindNode(b);

            if (nodeA == null || nodeB == null) return;

            var edge = new Edge(nodeA, nodeB);
            if (edges.Add(edge))
            {
                nodeA.edges.Add(edge);
                nodeB.edges.Add(edge);
            }
        }
        public void DrawGraph()
        {
            Gizmos.color = Color.red;
            foreach (Edge edge in edges)
            {
                Gizmos.DrawLine(edge.a.octreeNode.bounds.center, edge.b.octreeNode.bounds.center);
            }
            foreach (var node in nodes.Values)
            {
                Gizmos.DrawWireSphere(node.octreeNode.bounds.center, 0.2f);
            }
        }
        Node FindNode(OctreeNode octreeNode)
        {
            nodes.TryGetValue(octreeNode, out Node node);
            return node;
        }
    }
}