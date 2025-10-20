using System.Collections;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Unity.VisualScripting;
using UnityEngine;
using Utils;

public class Launcher : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform shootTransform;
    public Transform bulletParent;
    public bool canShoot = false;
    [Range(0, 5f)]
    public float genDistance = 2f;
    [Header("Dir info")]
    [Range(0, 4f)]
    public float xRange = 2f;
    [Range(0, 4f)]
    public float yRange = 1f;
    [Header("shoot info")]
    private float shootTimer = 0f;

    public void GenerateBullet()
    {
        if (bulletPrefab == null) return;

        if (shootTimer > GlobalManager.instance.ShootGap)
        {
            //GameObject bullet = Instantiate(bulletPrefab);
            GameObject bullet = ObjectPoolManager.Instance.GetObject(bulletPrefab);
            Vector3 dir = shootTransform.position - transform.position;
            dir.Normalize();
            float y = Mathf.Sign(dir.y);
            Vector3 randomDir = new Vector3(Random.Range(-xRange, xRange), Random.Range(0, yRange) * y, 0);
            randomDir.Normalize();
            bullet.transform.position = transform.position + randomDir * Random.Range(0, genDistance);
            Bullet bulletScript = bullet.GetComponent<Bullet>();
            bulletScript.SetVelocity(dir.x, dir.y);
            shootTimer = 0f;
        }
        else
        {
            shootTimer += Time.deltaTime;
        }
    }

}
