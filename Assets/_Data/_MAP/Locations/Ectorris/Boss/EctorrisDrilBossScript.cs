using System;
using UnityEngine;
using UnityEngine.UI;

public class EctorrisDrilBossScript : Enemy_Script
{
    [SerializeField] private Slider bossHealthBar;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject == player.gameObject)
        {
            bossHealthBar.enabled = true;
        }
    }
}