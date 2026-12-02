using UnityEngine;
using System;

public class XPManager : MonoBehaviour
{
    public static XPManager Instance;

    public int currentLevel = 1;
    public int currentXP = 0;

    public int baseXP = 50;
    public int XPIncreasePerLvl = 25;

    public int XPToNextLevel => baseXP + (currentLevel - 1) * XPIncreasePerLvl;

    public event Action<int, int> OnXPChange;
    public event Action<int> OnLevelUp;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }

        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        OnXPChange?.Invoke(currentXP, XPToNextLevel);
    }

    public void AddXP(int amount)
    {
        if (amount <= 0) return;

        currentXP += amount;

        while (currentXP >= XPToNextLevel)
        {
            currentXP -= XPToNextLevel;
            currentLevel++;

            Debug.Log("LEVEL UP!" + currentLevel);

            OnLevelUp?.Invoke(currentLevel);
        }

        OnXPChange?.Invoke(currentXP, XPToNextLevel);
    }
}
