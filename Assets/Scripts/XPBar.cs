using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class XPBar : MonoBehaviour
{
    public Slider XPSlider;
    public TMP_Text levelText;

    private void Start()
    {
        XPManager.Instance.OnXPChange += UpdateXP;
        XPManager.Instance.OnLevelUp += UpdateLevel;

        UpdateXP(
            XPManager.Instance.currentXP,
            XPManager.Instance.XPToNextLevel
            );

        UpdateLevel(XPManager.Instance.currentLevel);
    }

    private void UpdateXP(int current, int required)
    {
        XPSlider.maxValue = required;
        XPSlider.value = current;
    }

    private void UpdateLevel(int level)
    {
        levelText.text = "Lvl " + level;
    }

    private void OnDestroy()
    {
        if (XPManager.Instance != null)
        {
            XPManager.Instance.OnXPChange -= UpdateXP;
            XPManager.Instance.OnLevelUp -= UpdateLevel;
        }

    }
}
