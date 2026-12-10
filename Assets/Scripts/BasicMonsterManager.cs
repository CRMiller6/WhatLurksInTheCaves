
using UnityEngine;
using TMPro;
// using System.Diagnostics;

public class BasicMonsterManager : MonoBehaviour
{
    public int totalDoorsCounter;
    public int doorCounterNumber = 0;

    public bool flashedAwayLeft = true;
    public bool flashedAwayMid = true;
    public bool flashedAwayRight = true;
    public bool flashedAwayBack = true;
    public bool flashedAwayDave = true;
    public bool flashedAwayJohn = true;

    public int doorsTillPlayerDave = 0;
    public int doorsTillPlayerJohn = 0;
    public int pickLeftDoor = 1;
    public int pickMiddleDoor = 2;
    public int pickRightDoor = 3;
    public int pickBackDoor = 4;

    public int playerPickDoor;

    public bool isDave = true;
    public bool isJohn = false;

    public int pickNextDoorDave;
    public int pickNextDoorJohn;

    public GameObject daveEyesLeft;
    public GameObject daveEyesMid;
    public GameObject daveEyesBack;
    public GameObject johnEyesMid;
    public GameObject johnEyesRight; 
    public GameObject johnEyesBack;

    public GameObject deathScreen;
    public TMP_Text doorDeathTell;
    public GameObject demoScreen;
    public GameObject instructions;
    public GameObject tempVignettePNG;

    public float animationStall;
    public float stallTime;

    public bool justAvoided;

    public GameObject realHand;
    public GameObject fakeHand;


    void Awake()
    {
        
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        daveEyesLeft.SetActive(false);
        daveEyesMid.SetActive(false);
        daveEyesBack.SetActive(false);

        johnEyesMid.SetActive(false);
        johnEyesRight.SetActive(false);
        johnEyesBack.SetActive(false);

        fakeHand.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        animationStall += Time.deltaTime;

        if (animationStall <= stallTime)
        {
            realHand.SetActive(false);
            fakeHand.SetActive(true);
        }

        if ((animationStall + 0.3) >= stallTime)
        {
            realHand.SetActive(true);
            fakeHand.SetActive(false);


            if (doorsTillPlayerDave == 0 && justAvoided == false)
            {
                if (pickNextDoorDave == 1 && flashedAwayDave == false)
                {
                    daveEyesLeft.SetActive(true);
                }
                else if (pickNextDoorDave == 2 && flashedAwayDave == false)
                {
                    daveEyesMid.SetActive(true);
                }
            }

            if (doorsTillPlayerJohn == 0 && justAvoided == false)
            {
                if (pickNextDoorJohn == 2 && flashedAwayJohn == false)
                {
                    johnEyesMid.SetActive(true);
                }
                else if (pickNextDoorJohn == 3 && flashedAwayJohn == false)
                {
                    johnEyesRight.SetActive(true);
                }
            }

            if (justAvoided == true && flashedAwayBack == false)
            {
                daveEyesBack.SetActive(true);
                johnEyesBack.SetActive(true);

                daveEyesLeft.SetActive(false);
                daveEyesMid.SetActive(false);

                johnEyesMid.SetActive(false);
                johnEyesRight.SetActive(false);
            }
        }
    }

    public void MonstersInYourDoors()
    {
        
    }

    public void FlashingMonsters()
    {
        if (doorsTillPlayerDave == 0 || doorsTillPlayerJohn == 0)
        {
            if (justAvoided == false){
                if (flashedAwayLeft == true && pickNextDoorDave == 1)
                {
                    flashedAwayDave = true;
                    daveEyesLeft.SetActive(false);
                }
                if (flashedAwayMid == true && pickNextDoorDave == 2 && doorsTillPlayerDave == 0)
                {
                    flashedAwayDave = true;
                    daveEyesMid.SetActive(false);
                }
                if (flashedAwayMid == true && pickNextDoorJohn == 2 && doorsTillPlayerJohn == 0)
                {
                    flashedAwayJohn = true;
                    johnEyesMid.SetActive(false);
                }
                if (flashedAwayRight == true && pickNextDoorJohn == 3)
                {
                    flashedAwayJohn = true;
                    johnEyesRight.SetActive(false);
                }
                if (flashedAwayBack == true && (pickNextDoorDave == 4 && pickNextDoorJohn == 4))
                {
                    flashedAwayDave = true;
                    flashedAwayJohn = true;
                }
            }

            else if (justAvoided == true)
            {
                if (flashedAwayBack == true)
                { 
                    daveEyesBack.SetActive(false);                    
                    johnEyesBack.SetActive(false);
                }

                daveEyesLeft.SetActive(false);
                daveEyesMid.SetActive(false);

                johnEyesMid.SetActive(false);
                johnEyesRight.SetActive(false);
                    
            }
        }
        else
        {
            flashedAwayLeft = false;
            flashedAwayMid = false;
            flashedAwayRight = false;
            flashedAwayBack = false;
        }
    }

    public void BasicMonsterPhase()
    {
        if (totalDoorsCounter >= doorCounterNumber) //if you go forward
        {
            Debug.Log("if u go forward");

            if (totalDoorsCounter < 30)
            {
                    //3-5


                if (flashedAwayBack == true && justAvoided == true)
                    {
                        doorsTillPlayerDave = Random.Range(3,7);
                        pickNextDoorDave = Random.Range(1,3);
                        doorsTillPlayerJohn = Random.Range(2,6);
                        pickNextDoorJohn = Random.Range(2,4);

                        //stop vignette
                        tempVignettePNG.SetActive(false);
                        //stop flashing/throbbing back button

                        //turn off bool
                        justAvoided = false;
                    }

                else if (flashedAwayBack != true && justAvoided == true)
                {
                    deathScreen.SetActive(true);
                    doorDeathTell.text = "You died on door: " + totalDoorsCounter;
                }

                else if (doorsTillPlayerDave == 0 && doorsTillPlayerJohn == 0 && (flashedAwayDave != true && flashedAwayJohn != true))
                {
                    if (playerPickDoor != pickNextDoorDave && playerPickDoor != pickNextDoorJohn)
                    {
                        //vignette
                        tempVignettePNG.SetActive(true);
                        //flashing/throbbing back button

                        //set up bool
                        justAvoided = true;
                    }    
                    else
                    {
                        deathScreen.SetActive(true);
                        doorDeathTell.text = "You died on door: " + totalDoorsCounter;
                    }
                    
                }


                else if (doorsTillPlayerDave == 0 && flashedAwayDave == true && doorsTillPlayerJohn != 0)
                {
                    doorsTillPlayerDave = Random.Range(3,6);
                    pickNextDoorDave = Random.Range(1,3); //x through y-1
                    doorsTillPlayerJohn --;
                }

                else if (doorsTillPlayerJohn == 0 && flashedAwayJohn == true && doorsTillPlayerDave != 0)
                {
                    doorsTillPlayerJohn = Random.Range(3,6);
                    pickNextDoorJohn = Random.Range(2,4);
                    doorsTillPlayerDave --;
                }

                // else if (doorsTillPlayerDave < 0 || doorsTillPlayerJohn < 0)
                // {
                //     deathScreen.SetActive(true);
                //     doorDeathTell.text = "You died on door: " + totalDoorsCounter;
                // }

                else if ((doorsTillPlayerDave == 0 && flashedAwayDave == false) || (doorsTillPlayerJohn == 0 && flashedAwayJohn == false))
                {
                    // deathScreen.SetActive(true);
                    doorsTillPlayerDave --;
                    doorsTillPlayerJohn --;
                    if (doorsTillPlayerDave < 0 || doorsTillPlayerJohn < 0)
                    {
                        deathScreen.SetActive(true);
                        doorDeathTell.text = "You died on door: " + totalDoorsCounter;
                    }

                }

                else if (doorsTillPlayerDave != 0 && doorsTillPlayerJohn != 0)
                {
                    doorsTillPlayerDave --;
                    doorsTillPlayerJohn --;
                }
                    
                flashedAwayDave = false;
                flashedAwayJohn = false;
                flashedAwayLeft = false;
                flashedAwayMid = false;
                flashedAwayRight = false;
                flashedAwayBack = false;
                    

                Debug.Log("TDC under 30");
                instructions.SetActive(false);

            }
            else if (totalDoorsCounter == 30)
            {
                Debug.Log("30");
                demoScreen.SetActive(true);
                // safe room
            }
            else if (30 < totalDoorsCounter && totalDoorsCounter < 60)
            {
                Debug.Log("30-60");
                //3-4
            }
            else if (totalDoorsCounter == 60)
            {
                Debug.Log("60");
                // safe
            }
            else if (60 < totalDoorsCounter && totalDoorsCounter < 90)
            {
                //2-4
            }
            else if (totalDoorsCounter == 90)
            {
                // safe
            }
            else if (90 < totalDoorsCounter && totalDoorsCounter < 100)
            {
                //1-3
            }
            else if (totalDoorsCounter == 100)
            {
                //WIN
            }

            doorCounterNumber += 1;
        }
        else if (totalDoorsCounter < doorCounterNumber)
        {
            //go backwards. monsters enter mid
            Debug.Log("backwards man");

            


            doorCounterNumber -= 1;
        }
    }
}
