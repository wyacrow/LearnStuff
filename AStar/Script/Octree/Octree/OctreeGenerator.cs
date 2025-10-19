using UnityEngine;

namespace Octrees
{
    public class OctreeGenerator : MonoBehaviour
    {
        public GameObject[] objects;
        public bool drawGraph = false;
        public bool drawNode = false;
        public float minNodeSize = 1f;  //用于控制最小的空间划分单位,防止无限空间划分
        Octree ot;

        public readonly Graph waypoints = new();

        void Awake() => ot = new Octree(objects, minNodeSize, waypoints);

        void OnDrawGizmos()
        {
            if (!Application.isPlaying) return;
            Gizmos.color = Color.green;
            //print(ot.bounds);
            Gizmos.DrawWireCube(ot.bounds.center, ot.bounds.size);
            if (drawNode)
                ot.root.DrawNode();
            if (drawGraph)
                ot.graph.DrawGraph();
        }
    }
    
}
