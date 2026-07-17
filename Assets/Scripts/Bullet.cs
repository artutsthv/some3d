using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float Speed;
    public Vector3 direction;

    MyGameManager GameManager;
    void Start()
    {
        GameManager = GameObject.Find("MyGameManager").GetComponent<MyGameManager>();
        Destroy(this.gameObject,5);
    }

    void Update()
    {
        transform.Translate(direction * Speed * Time.deltaTime);        
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.transform.tag == "Player" || collision.transform.tag == "Bullet" || collision.transform.tag == "Turret")//гавнокод вроді
        {
            return;
        }

        if (collision.transform.tag == "Enemy")
        {
             GameManager.EnemyDied(collision.gameObject);
        }
        Destroy(gameObject);
    }
}
