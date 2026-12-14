using System;
using UnityEngine;
using UnityEngine.UI;

public class EctorrisDrilBossScript : Enemy_Script
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject == player.gameObject)
        {
            EbableOrDissableBossBar(true);
        }
    }
}