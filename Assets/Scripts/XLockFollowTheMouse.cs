// using System.Numerics;
// using System.Numerics;
using UnityEngine;

public class XLockFollowTheMouse : MonoBehaviour
{
    public bool turnedAround = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 mouseScreenPos = Input.mousePosition;

        mouseScreenPos.z = Mathf.Abs(Camera.main.transform.position.z - transform.position.z);

        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(mouseScreenPos);

        if (mouseWorldPos.y >= 0 && turnedAround == false)
        {
            transform.position = new Vector3((mouseWorldPos.x + 1.53f), transform.position.y, 0);    
        }

        else if (mouseWorldPos.y < 0 && turnedAround == false)
        {
            transform.position = new Vector3((mouseWorldPos.x + 1.53f), (mouseWorldPos.y - 2.8f), 0);
        }

        if (mouseWorldPos.y >= 0 && turnedAround == true)
        {
            transform.position = new Vector3((mouseWorldPos.x + 1.53f), transform.position.y, -9);
        }

        else if (mouseWorldPos.y < 0 && turnedAround == true)
        {
            transform.position = new Vector3((mouseWorldPos.x + 1.53f), (mouseWorldPos.y - 2.8f), -9);
        }
        

        
    }
}
