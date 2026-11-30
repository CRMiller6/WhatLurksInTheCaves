using UnityEngine;

public class TurnAround : MonoBehaviour
{
    public bool turned = false;

    public Flashlight flashlightScript;
    public XLockFollowTheMouse handFollowsScript;


    public void Turn()
    {
        transform.Rotate(0,180,0);

        if (turned == false)
        {
            turned = true;
            flashlightScript.turnedBack = true;
            handFollowsScript.turnedAround = true;
        }

        else if (turned == true)
        {
            turned = false;
            flashlightScript.turnedBack = false;
            handFollowsScript.turnedAround = true;
        }

        flashlightScript.TurnAroundFlashlightHitBoxs();
    }

}
