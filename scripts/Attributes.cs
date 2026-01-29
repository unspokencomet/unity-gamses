using UnityEngine;

public class attributes : MonoBehaviour
{

public int health;
public int Damage;

public void TakeDamage(int amount)
    {
        health -= amount;
    }

public void DealDamage(GameObject target)
    {
        var atm = target.GetComponent<attributes>();
        if(atm != null)
        {
            atm.TakeDamage(Damage);
        }
    }

}
