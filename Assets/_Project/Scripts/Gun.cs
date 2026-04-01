using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class Gun : MonoBehaviour
{
    [SerializeField] private float _fireRate = 3f;
    [SerializeField] private float _fireRange = 8f;
    [SerializeField] public Bullet bulletPrefab;

    private IObjectPool<Bullet> pool;
    private int _capacity = 10;
    private int _maxCapacity = 20;
    private bool _poolCheck;
    //private Vector2 _lastDir;
    private float _lastShoot = 0f;
    public Vector2 shootDir;
    Player player;

    private bool CanShoot()
    {
        float shootTime = _lastShoot + _fireRate;

        if(Time.time > shootTime )
        {
            return true;
        }
        return false;
    }
    private void Shoot(Vector2 direction)
    {
        _lastShoot = Time.time;
        Vector2 spawnPosition = transform.position;
        Vector2 fireDirection = Vector2.up;
        Bullet projectile = pool.Get();
        projectile.transform.position = spawnPosition;
        projectile.SetBulletDir(direction);
    }
    void Awake()
    {
        player = GetComponentInParent<Player>();

        pool = new ObjectPool<Bullet>(Create, OnGetBullet, OnReleaseBullet, OnDestroyBullet, _poolCheck, _capacity, _maxCapacity);
    }
    void Update()
    {
        //if (player.direction != Vector2.zero && CanShoot())
        //{
        //    _lastDir = player.direction;
        //    Shoot(_lastDir);
        //}

        if (CanShoot()) { Shoot(player.lastDir); }
    }

    private Bullet Create()
    {
        Bullet bullet = Instantiate(bulletPrefab, transform);
        bullet.gameObject.SetActive(false);
        bullet.SetBulletPool(pool);
        return bullet;
    }

    private void OnGetBullet(Bullet bullet)
    {
        bullet.gameObject.SetActive(true);
    }

    private void OnReleaseBullet(Bullet bullet)
    {
        bullet.gameObject.SetActive(false);
    }

    private void OnDestroyBullet(Bullet bullet)
    {
        Destroy(bullet.gameObject);
    }
}
