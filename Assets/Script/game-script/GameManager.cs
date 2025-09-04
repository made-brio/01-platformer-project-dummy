using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public int coinCount = 0;
    public int lifeCount = 3;

    public TMP_Text coinText;
    public TMP_Text lifeText;

    private void Awake()
    {
        Reset();
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); 
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void AddCoin()
    {
        coinCount++;
        UpdateUI();
    }
    public void Reset()
    {
        lifeCount = 3;
        coinCount=0;
        UpdateUI();
    }
    public void UpdateUI()
    {
        if (coinText) coinText.text =  coinCount.ToString();
        if (lifeText) lifeText.text =  lifeCount.ToString();
    } 
}
