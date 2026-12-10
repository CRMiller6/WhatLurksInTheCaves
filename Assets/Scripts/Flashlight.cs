using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
// using System.Collections.Generic;





public class Flashlight : MonoBehaviour
{
   public BasicMonsterManager basicMonsterManagerRefrence;
   public TurnAround turnAroundScript;

   public bool turnedBack = false;

   public GameObject leftDoor;
   public GameObject middleDoor;
   public GameObject rightDoor;
   public GameObject backDoor;

   public Camera playerCamera;
   
   public SpriteRenderer leftDoorSprite;
   public SpriteRenderer middleDoorSprite;
   public SpriteRenderer rightDoorSprite;
   public SpriteRenderer backDoorSprite;

   public GameObject leftFlashHitBox;
   public GameObject midFlashHitBox;
   public GameObject rightFlashHitBox;
   public GameObject backFlashHitBox;

   public GameObject turnAroundButton;
   
   public float leftFlashTime;
   public float middleFlashTime;
   public float rightFlashTime;
   public float backFlashTime;
   
   public TMP_Text flashTimeText;

   public float leftDoorEnterTimer;
   public float rightDoorEnterTimer;
   public float middleDoorEnterTimer;
   public float backDoorEnterTimer;

   public float doorJustOpenedTimer;
   public float doorMoveAnimTime;

   public TMP_Text doorEnterText;

   public TMP_Text totalDoorsEnteredText;
   
   public bool lDoorSelect = false;
   public bool mDoorSelect = false;
   public bool rDoorSelect = false;
   public bool bDoorSelect = false;

   public bool flashLightOn = false;
   public bool midFlashing = false;
   public bool leftFlashing = false;
   public bool rightFlashing = false;
   public bool backFlashing = false;

   public GameObject spotLightFlashLight;

   public int doorCounter = 0;

   public float flashLightCooldown = 0f;
   public float flashLightBattery;
   public float totalBatteryForSection;

   public GameObject batteryBarsHolder;

   public float justExitMiddle = 1f;
   public float justExitLeft = 1f;
   public float justExitRight = 1f;
   public float justExitBack = 1f;

   public float timeToEnterDoor = 1f;

   public int midDoorCounter;
   public int leftDoorCounter;
   public int rightDoorCounter;
   public int backDoorCounter;
   public int totalDoorsCounter;

   public float timeNeededToFlashAway = 0.3f;

   public Animator cameraAnimator;



   void Start()
   {
    leftDoorSprite.color = Color.black;
    middleDoorSprite.color = Color.black;
    rightDoorSprite.color = Color.black;
    backDoorSprite.color = Color.black;

    basicMonsterManagerRefrence.stallTime = doorMoveAnimTime;
    totalBatteryForSection = flashLightBattery;
    if (totalDoorsCounter <= 1)
        {
            turnAroundButton.SetActive(false);
        }
   }


   void Update()
   {
        flashLightCooldown += Time.deltaTime;
        if (flashLightCooldown >= 0.5 && Input.GetMouseButton(0))
        {
            flashLightOnAndOff();
        }

        if (flashLightOn == false || flashLightBattery <= 0)
        {
            StopFlashingTheLeftDoor();
            StopFlashingTheMiddleDoor();
            StopFlashingTheRightDoor();
            StopFlashingTheBackDoor();
        }
        
        if (flashLightOn == true && (leftFlashing == true || midFlashing == true || rightFlashing == true || backFlashing == true))
        {
            flashLightBattery -= Time.deltaTime;
        }

        RemoveBatteryIcon();

        justExitMiddle += Time.deltaTime;
        justExitLeft += Time.deltaTime;
        justExitRight += Time.deltaTime;
        justExitBack += Time.deltaTime;

        doorJustOpenedTimer += Time.deltaTime;

        
        flashTimeText.text = "Flashlight Battery Left: " + flashLightBattery + " seconds"/*"Left: " + leftFlashTime + "\n" + "Mid: " + middleFlashTime + "\n" + "Right: " + rightFlashTime + "\n" + "Back: " + backFlashTime*/;
        doorEnterText.text = "Left: " + leftDoorEnterTimer + "\n" + "Mid: " + middleDoorEnterTimer + "\n" + "Right: " + rightDoorEnterTimer + "\n" + "Back: " + backDoorEnterTimer;
        totalDoorsEnteredText.text = "Total: " + totalDoorsCounter + "\n" + "Left: " + leftDoorCounter + "\n" + "Mid: " + midDoorCounter + "\n" + "Right: " + rightDoorCounter + "\n" + "Back: " + backDoorCounter;

        if (Input.GetKey(KeyCode.A) && (doorJustOpenedTimer >= doorMoveAnimTime) && (mDoorSelect == false && rDoorSelect == false && turnedBack == false && bDoorSelect == false))
        {    
            lDoorSelect = true;
            leftDoorEnterTimer += Time.deltaTime;
        }
        else if (Input.GetKeyUp(KeyCode.A))
        {
            lDoorSelect = false;
        }

        if (Input.GetKey(KeyCode.W) && (doorJustOpenedTimer >= doorMoveAnimTime) && (lDoorSelect == false && rDoorSelect == false && turnedBack == false && bDoorSelect == false))
        {    
            mDoorSelect = true;
            middleDoorEnterTimer += Time.deltaTime;
        }
        else if (Input.GetKeyUp(KeyCode.W))
        {
            mDoorSelect = false;
        }

        if (Input.GetKey(KeyCode.D) && (doorJustOpenedTimer >= doorMoveAnimTime) && (lDoorSelect == false && mDoorSelect == false && turnedBack == false && bDoorSelect == false))
        {    
            rDoorSelect = true;
            rightDoorEnterTimer += Time.deltaTime;
        }
        else if (Input.GetKeyUp(KeyCode.D) && (doorJustOpenedTimer >= doorMoveAnimTime))
        {
            rDoorSelect = false;
        }

        if ((Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.W)) && (doorJustOpenedTimer >= doorMoveAnimTime) && turnedBack == true && (lDoorSelect == false && mDoorSelect == false && rDoorSelect == false) && totalDoorsCounter > 0)
        {
            bDoorSelect = true;
            backDoorEnterTimer += Time.deltaTime;
        }
        else if ((Input.GetKeyUp(KeyCode.S) || Input.GetKey(KeyCode.W)) && (doorJustOpenedTimer >= doorMoveAnimTime))
        {
            bDoorSelect = false;
        }

        if (flashLightBattery > 0)
        {
            if (leftFlashing == true)
            {
                leftFlashTime += Time.deltaTime;
                if (leftFlashTime >= timeNeededToFlashAway)
                {
                    basicMonsterManagerRefrence.flashedAwayLeft = true;
                    basicMonsterManagerRefrence.FlashingMonsters();
                }
            }

            if (midFlashing == true)
            {
                middleFlashTime += Time.deltaTime;
                if (middleFlashTime >= timeNeededToFlashAway)
                {
                    basicMonsterManagerRefrence.flashedAwayMid = true;
                    basicMonsterManagerRefrence.FlashingMonsters();
                }
            }
            
            if (rightFlashing == true)
            {
                rightFlashTime += Time.deltaTime;
                if (rightFlashTime >= timeNeededToFlashAway)
                {
                    basicMonsterManagerRefrence.flashedAwayRight = true;
                    basicMonsterManagerRefrence.FlashingMonsters();
                }
            }

            if (backFlashing == true)
            {
                backFlashTime += Time.deltaTime;
                if (backFlashTime >= timeNeededToFlashAway)
                {
                    basicMonsterManagerRefrence.flashedAwayBack = true;
                    basicMonsterManagerRefrence.FlashingMonsters();
                }
            }
        }
        moveToNextDoor();
   }

   public void RemoveBatteryIcon()
    {
        if (flashLightBattery <= (totalBatteryForSection * 0.85))
        {
            Debug.Log("85% battery");
            batteryBarsHolder.transform.GetChild(0).gameObject.SetActive(false);
        }
        if (flashLightBattery <= (totalBatteryForSection * 0.65))
        {
            Debug.Log("65% battery");
            batteryBarsHolder.transform.GetChild(1).gameObject.SetActive(false);
        }
        if (flashLightBattery <= (totalBatteryForSection * 0.45))
        {
            Debug.Log("45% battery");
            batteryBarsHolder.transform.GetChild(2).gameObject.SetActive(false);
        }
        if (flashLightBattery <= (totalBatteryForSection * 0.25))
        {
            Debug.Log("25% battery");
            batteryBarsHolder.transform.GetChild(3).gameObject.SetActive(false);
        }
        if (flashLightBattery <= 0)
        {
            Debug.Log("0% battery");
            batteryBarsHolder.transform.GetChild(4).gameObject.SetActive(false);
        }
    }

   public void TurnAroundFlashlightHitBoxs() //called in Turn Around Script
    {
        if (turnedBack == true)
        {
            leftFlashHitBox.SetActive(false);
            midFlashHitBox.SetActive(false);
            rightFlashHitBox.SetActive(false);
            backFlashHitBox.SetActive(true);

            rDoorSelect = false;
            mDoorSelect = false;
            lDoorSelect = false;
            turnedBack = true;
        }

        if (turnedBack == false)
        {
            leftFlashHitBox.SetActive(true);
            midFlashHitBox.SetActive(true);
            rightFlashHitBox.SetActive(true);
            backFlashHitBox.SetActive(false);

            bDoorSelect = false;
            turnedBack = false;
        }
        
    }

   public void flashLightOnAndOff()
   {
        if (flashLightOn == false  && flashLightBattery > 0)
        {
            flashLightOn = true;
            flashLightCooldown = 0;
            spotLightFlashLight.SetActive(true);
        }
        else if (flashLightOn == true)
        {
            flashLightOn = false;
            flashLightCooldown = 0;
            spotLightFlashLight.SetActive(false);
        }
   }

   public void moveToNextDoor()
   {
        if (leftDoorEnterTimer >= timeToEnterDoor)
        {
            leftDoorCounter += 1;
            totalDoorsCounter += 1;
            cameraAnimator.SetTrigger("LeftCameraZoom");
            basicMonsterManagerRefrence.playerPickDoor = 1;
            enterDoorDefaultSettings();
        }

        if (middleDoorEnterTimer >= timeToEnterDoor)
        {
            midDoorCounter += 1;
            totalDoorsCounter += 1;
            cameraAnimator.SetTrigger("MidCameraZoom");
            basicMonsterManagerRefrence.playerPickDoor = 2;
            enterDoorDefaultSettings();
        }

        if (rightDoorEnterTimer >= timeToEnterDoor)
        {
            rightDoorCounter += 1;
            totalDoorsCounter += 1;
            cameraAnimator.SetTrigger("RightCameraZoom");
            basicMonsterManagerRefrence.playerPickDoor = 3;
            enterDoorDefaultSettings();
        }

        if (backDoorEnterTimer >= timeToEnterDoor)
        {
            backDoorCounter += 1;
            totalDoorsCounter -= 1;
            cameraAnimator.SetTrigger("BackCameraZoom");
            basicMonsterManagerRefrence.playerPickDoor = 4;
            enterDoorDefaultSettings();
        }
        

   }
   
   public void enterDoorDefaultSettings()
    {
        basicMonsterManagerRefrence.totalDoorsCounter = totalDoorsCounter;
        basicMonsterManagerRefrence.BasicMonsterPhase();
        basicMonsterManagerRefrence.animationStall = 0;
        

        middleDoorEnterTimer = 0;
        leftDoorEnterTimer = 0;
        rightDoorEnterTimer = 0;
        backDoorEnterTimer = 0;

        doorJustOpenedTimer = 0;

        leftFlashTime = 0;
        middleFlashTime = 0;
        rightFlashTime = 0;
        backFlashTime = 0;

        lDoorSelect = false;
        mDoorSelect = false;
        rDoorSelect = false;

        if (totalDoorsCounter >= 1)
        {
            turnAroundButton.SetActive(true);
        }
        else if (totalDoorsCounter < 1)
        {
            turnAroundButton.SetActive(false);
            turnAroundScript.Turn();
        }
    }

   public void FlashTheMiddleDoor()
   {
        if (justExitMiddle >= 0.1)
        {    
            if (flashLightOn == true  && flashLightBattery > 0)
            {
                middleDoorSprite.color = Color.yellow;
                midFlashing = true;

                leftFlashing = false;
                leftDoorSprite.color = Color.black;

                rightFlashing = false;
                rightDoorSprite.color = Color.black;

                backFlashing = false;
                backDoorSprite.color = Color.black;
            }
            else
            {
                middleDoorSprite.color = Color.black;
                midFlashing = false;
            }
        }
   }

   public void StopFlashingTheMiddleDoor()
   {
        middleDoorSprite.color = Color.black;
        midFlashing = false;
        justExitMiddle = 0;
        Debug.Log ("exiting mid");
   }

   public void FlashTheLeftDoor()
   {
        if (justExitLeft >= 0.1)
        {
            if (flashLightOn == true  && flashLightBattery > 0)
            {
                leftDoorSprite.color = Color.yellow;
                leftFlashing = true;

                midFlashing = false;
                middleDoorSprite.color = Color.black;

                rightFlashing = false;
                rightDoorSprite.color = Color.black;

                backFlashing = false;
                backDoorSprite.color = Color.black;
            }
            else 
            {
                leftDoorSprite.color = Color.black;
                leftFlashing = false;
            }
        }
   }

   public void StopFlashingTheLeftDoor()
   {
        leftDoorSprite.color = Color.black;
        leftFlashing = false;
        justExitLeft = 0;
        Debug.Log ("exiting left");
   }

    public void FlashTheRightDoor()
   {
        if (justExitRight >= 0.1)
        {
            if (flashLightOn == true && flashLightBattery > 0)
            {
                rightDoorSprite.color = Color.yellow;
                rightFlashing = true;

                midFlashing = false; 
                middleDoorSprite.color = Color.black;

                leftFlashing = false;
                leftDoorSprite.color = Color.black;

                backFlashing = false;
                backDoorSprite.color = Color.black;
            }
            else 
            {
                rightDoorSprite.color = Color.black;
                rightFlashing = false;
            }
        }
   }

   public void StopFlashingTheRightDoor()
   {
        rightDoorSprite.color = Color.black;
        rightFlashing = false;
        justExitRight = 0;
        Debug.Log ("exiting right");
   }

   public void FlashTheBackDoor()
    {
        if (justExitBack >= 0.1)
        {
            if (flashLightOn == true && flashLightBattery > 0)
            {
                backDoorSprite.color = Color.yellow;
                backFlashing = true;

                leftFlashing = false;
                leftDoorSprite.color = Color.black;
                
                midFlashing = false;
                middleDoorSprite.color = Color.black;

                rightFlashing = false;
                rightDoorSprite.color = Color.black;
            }
            else
            {
                backDoorSprite.color = Color.black;
                backFlashing = false;
            }
        }
    }

    public void StopFlashingTheBackDoor()
    {
        backDoorSprite.color = Color.black;
        backFlashing = false;
        justExitBack = 0;
        Debug.Log("exiting back");
    }

}
