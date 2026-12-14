using UnityEngine;

public class Currency : MonoBehaviour
{
    [SerializeField] private int currentMoney;

    public void AddMoney(int money){
        
        currentMoney += money;
    }
}
