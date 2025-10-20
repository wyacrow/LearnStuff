using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Utils;

public class Bullet : PoolObject
{
    public float moveSpeed = 4f;
    public float trailTime = .4f;
    public Rigidbody rb;
    public override void Init()
    {
        base.Init();
        // TrailRenderer renderer = GetComponent<TrailRenderer>();
        // renderer.Clear();
    }

    public override void Reset()
    {
        base.Reset();
        TrailRenderer renderer = GetComponent<TrailRenderer>();
        renderer.Clear();
    }
    public void SetVelocity(float x, float y)
    {
        rb.velocity = new Vector3(x, y, 0) * moveSpeed;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            // do sth
            Debug.Log("hit player");
            ObjectPoolManager.Instance.ReturnObject(gameObject);
            //Destroy(gameObject);
        }
    }

    void OnBecameInvisible()
    {
        //Destroy(gameObject);
        Debug.Log("Bullet returned");
        ObjectPoolManager.Instance.GetObject(gameObject);
    }

}
