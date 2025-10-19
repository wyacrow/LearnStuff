using Unity.VisualScripting;
using UnityEngine;

namespace Octrees
{
    public class OctreeObject
    {
        Bounds bounds;
        public OctreeObject(GameObject obj)
        {
            bounds = obj.GetComponent<Collider>().bounds;
        }

        public bool Intersects(Bounds hitBounds)
        {
            return bounds.Intersects(hitBounds);
        }

    }
}