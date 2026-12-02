using UnityEngine;

[RequireComponent(typeof(Health))]
public class EnemyXP : MonoBehaviour
{
    public int XPReward = 10;

    private Health health;

    private void Awake()
    {
        health = GetComponent<Health>();
    }

    private void OnEnable()
    {
        health = GetComponent<Health>();
        
        if (health != null)
        {
            health.OnDeath += GiveXP;
            Debug.Log("xp connected to helth");
        }
    }

    private void OnDisable()
    {
        if (health != null)
        {
            health.OnDeath -= GiveXP;
        }
    }

    private void GiveXP()
    {
        Debug.Log("Enemy killed + 10 XP");

        if (XPManager.Instance == null)
        {

            Debug.Log("XP Manager not found");
            return;
        }

        XPManager.Instance.AddXP(XPReward);
    }
}
