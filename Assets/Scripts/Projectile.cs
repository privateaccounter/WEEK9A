using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float speed = 10f;
    public float lifetime = 3f;

    private float timer;
    private ObjectPool poolManager;

    void OnEnable()
    {
        timer = lifetime;
        poolManager = FindFirstObjectByType<ObjectPool>();
    }

    void Update()
    {
        transform.Translate(Vector3.up * speed * Time.deltaTime);

        timer -= Time.deltaTime;

        if (timer <= 0f)
        {
            poolManager.ReturnObjectToPool(gameObject);
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        poolManager.ReturnObjectToPool(gameObject);
    }
}