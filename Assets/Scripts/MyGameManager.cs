using System.Collections.Generic;
using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.SceneManagement;


public class MyGameManager : MonoBehaviour
{
    [SerializeField]
    Enemy enemy;// щоб робити різні варіації ворогів достатньо просто додати ще префабів і теж рандомізувати їх

    public List<Enemy> enemies;
    int enemiesToSpawn = 1;

    [SerializeField] Transform spawnCenter;
    [SerializeField] float spawnRadius = 10f;

    [SerializeField]
    GameObject[] enemyDrop;

    [SerializeField]
    GameObject GameOverMessage;

    NavMeshSurface navMesh;

    bool gameOver = false;

    void Start()
    {
        enemies = new List<Enemy>();

        navMesh = GameObject.Find("NavMesh").GetComponent<NavMeshSurface>();
        UpdateNavMesh();
    }

    void Update()
    {
        if (enemies.Count == 0)// моби можуть вмирати не від куль і тоді ця логіка не буде працювати
        {
            SpawnEnemies();
        }
    }
    void SpawnEnemies()
    {
        for (int i = 0; i < enemiesToSpawn; i++)
        {
            var e = Instantiate(enemy, GetRandomPointInCircle(), Quaternion.identity);
            enemies.Add(e);
        }
        enemiesToSpawn += 1;
    }

    Vector3 GetRandomPointInCircle()
    {
        float angle = Random.Range(0f, Mathf.PI * 2f);
        float radius = spawnRadius;

        float x = Mathf.Cos(angle) * radius;
        float z = Mathf.Sin(angle) * radius;

        return spawnCenter.position + new Vector3(x, 0, z);
    }

    public void EnemyDied(GameObject e)// усі вороги повинні вмирати саме цією функцією
    {
        enemies.Remove(e.GetComponent<Enemy>());

        var drop = enemyDrop[Random.Range(0, 4)];
        if (drop != null) 
        {
            Instantiate(drop, e.transform.position, Quaternion.identity);
        }

        Destroy(e);
    }

    public void RestartButton()
    {
        SceneManager.LoadScene("SampleScene");
        Time.timeScale = 1f;
    }

    public void ExitButton()
    {
        SceneManager.LoadScene("MainMenu");
        Time.timeScale = 1f;
    }

    public void UpdateNavMesh()
    {
        navMesh.BuildNavMesh();

        //foreach (var e in enemies)
        //{
        //    e.GetComponent<NavMeshAgent>().ResetPath();
        //    if(e.BuildingToAttack != null)
        //    {
        //        e.GetComponent<NavMeshAgent>().SetDestination(e.BuildingToAttack.transform.position);
        //    }
        //    else
        //    {
        //        e.GetComponent<NavMeshAgent>().SetDestination(e.Goal.transform.position);
        //    }
        //}
    }

    public void GameOver()
    {
        if (!gameOver)
        {
            gameOver = true;
            Time.timeScale = 0f;
            Debug.Log("Game over");
            GameOverMessage.SetActive(true);
        } //Зробити паузу
    }
}
