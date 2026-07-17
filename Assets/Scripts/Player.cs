using System.Collections;
using System.Collections.Generic;
using System.Threading;
using TMPro;
using UnityEngine;

public class Player : MonoBehaviour
{
    public float Speed = 10;
    public float JumpForce = 5;
    public float SpeedWhileJump = 5;
    public float ShootingSpeed = 5000;//reload time in seconds 

    float shootTime = 0;

    Rigidbody rb;
    Camera cam;
    [SerializeField]
    Bullet bullet;

    [SerializeField]
    TextMeshProUGUI text;
    int Balls = 0;
    int Cubes = 0;
    int Sillynders = 0;

    bool buildMode = false;
    [SerializeField]
    GameObject Turret;
    [SerializeField]
    GameObject Barrel;
    int turretCraft = 2;
    int barrelCraft = 2;


    bool isOnGround = true;

    MyGameManager gameManager;
    CursorManager cursorManager;
    PauseManager pauseManager;

    Structure s = Structure.None;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        cam = GameObject.Find("Main Camera").GetComponent<Camera>();

        gameManager = GameObject.Find("MyGameManager").GetComponent<MyGameManager>();
        cursorManager = GameObject.Find("MyGameManager").GetComponent<CursorManager>();
        pauseManager = GameObject.Find("MyGameManager").GetComponent<PauseManager>();
    }

    void Update()
    {
        if (pauseManager.isPaused)
        {
            return;
        }
        Jump();
        Rotate();
        Shoot();
        Build();
    }

    private void FixedUpdate()
    {
        Move();
    }

    void Build()
    {
        if (buildMode)
        {
            cursorManager.SetCursorForBuilding();
        }
        else
        {
            cursorManager.SetCursorForAtacking();
        }

        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            buildMode = true;
            s = Structure.Turret;
        }
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            buildMode = true;
            s = Structure.Barricade;
        }

        if (Input.GetMouseButtonDown(0) && buildMode == true)
        {
            if (s == Structure.Turret && Sillynders >= turretCraft)
            {
                SpawnTurret();
            }
            else if (s == Structure.Barricade && Cubes >= barrelCraft)
            {
                SpawnBarrel();
            }
            buildMode = false;
        }
    }
    void SpawnTurret()
    {
        Ray ray = cam.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit))
        {
            Sillynders -= turretCraft;
            Instantiate(Turret, new Vector3(hit.point.x, 0, hit.point.z), Quaternion.identity);
            UpdateTextBar();
        }
    }
    void SpawnBarrel()
    {
        Ray ray = cam.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit))
        {
            var positionToSpawn = new Vector3(hit.point.x, 0, hit.point.z);

            var directionToPlayer = positionToSpawn - transform.position;
            directionToPlayer.y = 0f;
            Quaternion rotation = Quaternion.LookRotation(directionToPlayer);


            Cubes -= barrelCraft;
            Instantiate(Barrel, positionToSpawn, rotation);
            gameManager.UpdateNavMesh();
            UpdateTextBar();
        }
    }

    void Shoot()
    {
        if (Input.GetMouseButton(0) && Time.time > shootTime && !buildMode)
        {
            shootTime = Time.time + ShootingSpeed;
            Ray ray = cam.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            Physics.Raycast(ray, out hit);
            Vector3 shootVector = hit.point - transform.position;
            shootVector.y = 0;

            Bullet bul = Instantiate(bullet, transform.position, Quaternion.identity);

            bul.direction = shootVector.normalized;

        }
    }

    void Rotate()
    {
        ///
    }

    void Move()
    {
        Vector3 input;
        if (isOnGround)
        {
            input = new Vector3(Input.GetAxis("Horizontal"), 0, Input.GetAxis("Vertical")) * Speed * Time.fixedDeltaTime;
        }
        else
        {
            input = new Vector3(Input.GetAxis("Horizontal"), 0, Input.GetAxis("Vertical")) * SpeedWhileJump * Time.fixedDeltaTime;
        }

        rb.MovePosition((transform.position + input));
    }

    void Jump()
    {
        //if (Input.GetKeyDown(KeyCode.Space) && isOnGround)
        //{
        //    rb.AddForce(Vector3.up * JumpForce);
        //    isOnGround = false;
        //}
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.transform.tag == "CanJump")
        {
            isOnGround = true;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.transform.tag == "PickUp")
        {
            if (other.GetComponent<BoxCollider>() != null)
            {
                Cubes++;
            }
            if (other.GetComponent<SphereCollider>() != null)
            {
                Balls++;
            }
            if (other.GetComponent<CapsuleCollider>() != null)
            {
                Sillynders++;
            }
            UpdateTextBar();
            Destroy(other.gameObject);
        }
    }
    void UpdateTextBar()
    {
        text.text = $"Cubes {Cubes} \nSillynders {Sillynders} \nBalls {Balls}";
    }
}
enum Structure
{
    None,
    Turret,
    Barricade
}




//using System.Collections;
//using System.Collections.Generic;
//using System.Threading;
//using TMPro;
//using UnityEngine;

//public class Player : MonoBehaviour
//{
//    public float Speed = 10;
//    public float JumpForce = 5;
//    public float SpeedWhileJump = 5;
//    public float ShootingSpeed = 5000;//reload time in seconds 

//    float shootTime = 0;

//    Rigidbody rb;
//    Camera cam;
//    [SerializeField]
//    Bullet bullet;

//    [SerializeField]
//    TextMeshProUGUI text;
//    int Balls = 0;
//    int Cubes = 0;
//    int Sillynders = 0;

//    bool buildMode = false;
//    [SerializeField]
//    GameObject Turret;
//    [SerializeField]
//    GameObject Barrel;
//    int turretCraft = 2;
//    int barrelCraft = 2;


//    bool isOnGround = true;

//    MyGameManager gameManager;
//    CursorManager cursorManager;
//    PauseManager pauseManager;

//    Structure s = Structure.None;

//    void Start()
//    {
//        rb = GetComponent<Rigidbody>();
//        cam = GameObject.Find("Main Camera").GetComponent<Camera>();

//        gameManager = GameObject.Find("MyGameManager").GetComponent<MyGameManager>();
//        cursorManager = GameObject.Find("MyGameManager").GetComponent<CursorManager>();
//        pauseManager = GameObject.Find("MyGameManager").GetComponent<PauseManager>();
//    }

//    void Update()
//    {
//        if (pauseManager.isPaused)
//        {
//            return;
//        }
//        Jump();
//        Rotate();
//        Shoot();
//        Build();
//    }

//    private void FixedUpdate()
//    {
//        Move();      
//    }

//    void Build()
//    {
//        if (Input.GetKeyDown(KeyCode.Space))
//        {
//            buildMode = !buildMode;

//            if (buildMode) 
//            {
//                cursorManager.SetCursorForBuilding();                
//            }
//            else
//            {
//                cursorManager.SetCursorForAtacking();
//            }
//        }
//        if (!buildMode)
//        {
//            s = Structure.None;
//        }

//        if (buildMode)
//        {
//            if (Input.GetKeyDown(KeyCode.Alpha1))
//            {
//                s = Structure.Turret;
//            }
//            if (Input.GetKeyDown(KeyCode.Alpha2))
//            {
//                s = Structure.Barricade;
//            }

//            if (Input.GetMouseButtonDown(0))
//            {
//                if (s == Structure.Turret && Sillynders >= turretCraft)
//                {
//                    SpawnTurret();
//                }
//                if (s == Structure.Barricade && Cubes >= barrelCraft)
//                {
//                    SpawnBarrel();
//                }
//            }
//        }
//    }
//    void SpawnTurret()
//    {
//        Ray ray = cam.ScreenPointToRay(Input.mousePosition);
//        RaycastHit hit;

//        if (Physics.Raycast(ray, out hit))
//        {
//            Sillynders -= turretCraft;
//            Instantiate(Turret, new Vector3(hit.point.x, 0, hit.point.z), Quaternion.identity);
//            UpdateTextBar();  
//        }
//    }
//    void SpawnBarrel()
//    {
//        Ray ray = cam.ScreenPointToRay(Input.mousePosition);
//        RaycastHit hit;

//        if (Physics.Raycast(ray, out hit))
//        {
//            var positionToSpawn = new Vector3(hit.point.x, 0, hit.point.z);

//            var directionToPlayer = positionToSpawn - transform.position;
//            directionToPlayer.y = 0f;
//            Quaternion rotation = Quaternion.LookRotation(directionToPlayer);


//            Cubes -= barrelCraft;
//            Instantiate(Barrel, positionToSpawn, rotation);
//            gameManager.UpdateNavMesh();
//            UpdateTextBar();
//        }
//    }

//    void Shoot()
//    {
//        if (Input.GetMouseButton(0) && Time.time > shootTime && !buildMode)
//        {
//            shootTime = Time.time + ShootingSpeed;
//            Ray ray = cam.ScreenPointToRay(Input.mousePosition);
//            RaycastHit hit;

//            Physics.Raycast(ray, out hit);
//            Vector3 shootVector = hit.point - transform.position;
//            shootVector.y = 0;

//            Bullet bul = Instantiate(bullet,transform.position,Quaternion.identity);

//            bul.direction = shootVector.normalized;

//        }
//    }

//    void Rotate()
//    {
//        ///
//    }

//    void Move()
//    {
//        Vector3 input;
//        if (isOnGround)
//        {
//            input = new Vector3(Input.GetAxis("Horizontal"), 0, Input.GetAxis("Vertical")) * Speed * Time.fixedDeltaTime;
//        }
//        else
//        {
//            input = new Vector3(Input.GetAxis("Horizontal"), 0, Input.GetAxis("Vertical")) * SpeedWhileJump * Time.fixedDeltaTime;
//        }

//        rb.MovePosition((transform.position + input));
//    }

//    void Jump()
//    {
//        //if (Input.GetKeyDown(KeyCode.Space) && isOnGround)
//        //{
//        //    rb.AddForce(Vector3.up * JumpForce);
//        //    isOnGround = false;
//        //}
//    }

//    private void OnCollisionEnter(Collision collision)
//    {
//        if (collision.transform.tag == "CanJump")
//        {
//            isOnGround = true;
//        }
//    }

//    private void OnTriggerEnter(Collider other)
//    {
//        if(other.transform.tag == "PickUp")
//        {
//            if(other.GetComponent<BoxCollider>() != null)
//            {
//                Cubes++;
//            }
//            if (other.GetComponent<SphereCollider>() != null)
//            {
//                Balls++;
//            }
//            if (other.GetComponent<CapsuleCollider>() != null)
//            {
//                Sillynders++;
//            }
//            UpdateTextBar();
//            Destroy(other.gameObject);
//        }
//    }
//    void UpdateTextBar()
//    {
//        text.text = $"Cubes {Cubes} \nSillynders {Sillynders} \nBalls {Balls}";
//    }
//}
//enum Structure
//{
//    None, 
//    Turret,
//    Barricade
//}
