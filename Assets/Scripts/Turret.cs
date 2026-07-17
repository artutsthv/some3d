using UnityEngine;

public class Turret : MonoBehaviour
{
    public float Radius = 10;
    
    Enemy target = null;
    MyGameManager gameManager;

    [SerializeField]
    Bullet bullet;
    public float ShootRate = 1;
    float nextShootTime = 0;

    void Start()
    {
        gameManager = GameObject.Find("MyGameManager").GetComponent<MyGameManager>();
        if( gameManager == null)
        {
            Debug.Log("Game Manager anal");
        }
    }

    void Update()
    {
        Detect();
        Shoot();
    }

    void Detect()
    {
        if (target == null) 
        {
            foreach (var e in gameManager.enemies)
            {
                if ( (e.transform.position - transform.position).magnitude < Radius)
                {
                    target = e;
                    Debug.Log("Target found");
                }
            }
        }
        if (target != null)
        {
            if ((target.transform.position - transform.position).magnitude > Radius)
            {
                target = null;
                Debug.Log("Target lost");
            }
        }
    }

    void Shoot()
    {
        if (Time.time > nextShootTime && target != null)
        {
            Debug.Log("Fucking shooting");
            nextShootTime = Time.time + ShootRate;

            Vector3 shootVector = target.transform.position - transform.position;
            shootVector.y = 0;

            Bullet bul = Instantiate(bullet, transform.position, Quaternion.identity);

            bul.direction = shootVector.normalized;

        }
    }
}
