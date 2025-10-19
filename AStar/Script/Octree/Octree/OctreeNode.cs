using System.Collections.Generic;
using UnityEngine;

namespace Octrees
{
    public class OctreeNode
    {
        private static int nextId;
        public readonly int id;
        public OctreeNode[] childNodes;
        public Bounds bounds;
        Bounds[] childBounds = new Bounds[8];
        public bool IsLeaf => childNodes == null;
        float minNodeSize;
        public List<OctreeObject> objects = new();

        public OctreeNode(Bounds bounds, float minNodeSize)
        {
            id = nextId++;
            this.bounds = bounds;
            this.minNodeSize = minNodeSize;
            Vector3 newSize = bounds.size * 0.5f;
            Vector3 centerOffset = bounds.size * 0.25f;
            Vector3 parentCenter = bounds.center;

            for (int i = 0; i < 8; i++)
            {
                Vector3 childCenter = parentCenter;
                childCenter.x += centerOffset.x * ((i & 1) == 0 ? -1 : 1);
                childCenter.z += centerOffset.z * ((i & 2) == 0 ? -1 : 1);
                childCenter.y += centerOffset.y * ((i & 4) == 0 ? -1 : 1);
                childBounds[i] = new Bounds(childCenter, newSize);
            }
        }
        public void Divide(GameObject obj) => Divide(new OctreeObject(obj));
        void Divide(OctreeObject octreeObject)
        {
            if (bounds.size.x < minNodeSize)
            {
                AddObject(octreeObject);
                return;
            }

            childNodes ??= new OctreeNode[8];

            bool intersectedChild = false;

            for (int i = 0; i < 8; i++)
            {
                childNodes[i] ??= new OctreeNode(childBounds[i], minNodeSize);
                if (octreeObject.Intersects(childBounds[i]))
                {
                    childNodes[i].Divide(octreeObject);
                    intersectedChild = true;
                }
            }

            if (!intersectedChild)
            {
                AddObject(octreeObject);
            }
            
        }

        void AddObject(OctreeObject octreeObject) => objects.Add(octreeObject);

        public void DrawNode()
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireCube(bounds.center, bounds.size);
            if (childNodes != null)
            {
                foreach (OctreeNode node in childNodes)
                {
                    node.DrawNode();
                }
            }
        }
    }
}