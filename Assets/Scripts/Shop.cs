using TMPro;
using UnityEngine;

public class Shop : MonoBehaviour
{
    [SerializeField]
    public int Money;

    [SerializeField]
    public int ShootingSpeed;

    [SerializeField]
    private int ShootingSpeedCost;

    [SerializeField]
    private int ShootingSpeedValueForUpgrade;

    //////////////////////////////////////
    [SerializeField]
    TextMeshProUGUI ShootSUUI;
   

    void Start()
    {
        UpdateUi();   
    }

    void Update()
    {
        
    }

    public void UpgradeSpeed()
    {
        if (Money >= ShootingSpeedCost)
        {
            ShootingSpeed += ShootingSpeedValueForUpgrade;
            Money -= ShootingSpeedCost;
        }
        else
        {
            NotEnoughMoney();
        }
        UpdateUi();
    }

    void UpdateUi()
    {        
        ShootSUUI.text = $"{ShootingSpeed} to {ShootingSpeed + ShootingSpeedValueForUpgrade}";
    }

    void NotEnoughMoney()//screen SHake + red text;
    {

    }
}
