using UnityEngine;

public class PowerCutter_Script : WeaponScript
{
    public override void SecondaryFire()
    {
        Debug.Log("BONK BONK");
    }

    public override void HitCheck()
    {
    }
}