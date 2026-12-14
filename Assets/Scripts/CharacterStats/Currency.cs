using UnityEngine;
using TMPro;

public class Currency : MonoBehaviour
{
    private int currentMoney = 0;
    [SerializeField] private TextMeshProUGUI CurrencyUI;

    private void Start()
    {
        CurrencyUI.text = "Coins: " + currentMoney.ToString();
    }

    public void AddMoney(int money){

        currentMoney += money;
    }

    private void Update(){
        CurrencyUI.text = "Coins: " + currentMoney.ToString();
    }
}
