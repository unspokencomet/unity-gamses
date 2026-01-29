using System;
using UnityEngine;

public class ButtonAction : MonoBehaviour
{
public attributes PlayerAtm;
public attributes enemyAtm;
public void onButtonClick()
    {
        PlayerAtm.DealDamage(enemyAtm.gameObject);
        Debug.Log("clicked");
    }

}
