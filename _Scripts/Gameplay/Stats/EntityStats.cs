using UnityEngine;

public class EntityStats:MonoBehaviour
{
    public Stat damage;
    public Stat defense;
    public Stat maxHealth;
    public Stat speed;
    [SerializeField]
    private int currentHealth;
    void Start() 
    {
        currentHealth  = maxHealth.GetValue();
    }
    public int GetMaxHealth()
    {
        return maxHealth.GetValue();
    }
    public void TakeDamage(int damageAmount)
    {
        currentHealth -= damageAmount;
    }
    //所有的伤害计算都在这里进行
    public virtual void DoDamage(EntityStats _targetStats)
    {
        _targetStats.TakeDamage(damage.GetValue());
    }
    public virtual void Die()
    {
        
    }
}
