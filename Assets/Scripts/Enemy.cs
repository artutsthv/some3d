using UnityEngine;
using UnityEngine.AI;

public class Enemy : MonoBehaviour
{
    NavMeshAgent agent;
    MyGameManager gameManager;

    public GameObject Goal;
    public GameObject BuildingToAttack = null;

    void Start()
    {
        Goal = GameObject.Find("EnemyGoal");
        gameManager = FindObjectOfType<MyGameManager>();
        agent = GetComponent<NavMeshAgent>();

        if (Goal != null)
            agent.SetDestination(Goal.transform.position);
    }

    void Update()
    {
        BuildingToAttack = FindNearestBuilding();

        if (BuildingToAttack != null)
        {
            float distToBuilding = Vector3.Distance(transform.position, BuildingToAttack.transform.position);
            float distToGoal = Vector3.Distance(transform.position, Goal.transform.position);

            // Якщо будівля ближче ніж фініш — йдемо до неї
            if (distToBuilding < distToGoal)
            {
                agent.SetDestination(BuildingToAttack.transform.position);

                // Якщо підійшли впритул — знищуємо
                if (distToBuilding < 1.5f)
                {
                    AttackTarget(BuildingToAttack);
                }
            }
            else
            {
                agent.SetDestination(Goal.transform.position);
            }
        }

        // Перевірка досягнення головної цілі
        if (Vector3.Distance(transform.position, Goal.transform.position) < 1.5f)
        {
            gameManager.GameOver();
        }
    }

    void AttackTarget(GameObject target)
    {
        Destroy(BuildingToAttack.gameObject);
        gameManager.UpdateNavMesh();
        gameManager.EnemyDied(gameObject);
        Destroy(gameObject);
    }

    GameObject FindNearestBuilding()
    {
        GameObject[] turrets = GameObject.FindGameObjectsWithTag("Turret");
        GameObject[] walls = GameObject.FindGameObjectsWithTag("Wall");

        GameObject nearest = null;
        float minDistance = Mathf.Infinity;

        // Об'єднуємо масиви для пошуку
        GameObject[] allBuildings = new GameObject[turrets.Length + walls.Length];
        turrets.CopyTo(allBuildings, 0);
        walls.CopyTo(allBuildings, turrets.Length);

        foreach (var obj in allBuildings)
        {
            float dist = Vector3.Distance(transform.position, obj.transform.position);
            if (dist < minDistance)
            {
                minDistance = dist;
                nearest = obj;
            }
        }
        return nearest;
    }
}