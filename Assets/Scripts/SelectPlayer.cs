using UnityEngine;

public class SelectPlayer : MonoBehaviour
{
    private int inputX, inputY;
    private bool isP1, isP2;
    private int joyId;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        isP1 = false;
        isP2 = false;
        inputX = 0;
        inputY = 0;
    }

    // Update is called once per frame
    void Update()
    {
        WASD();
        Arrows();
        
        GameController.instance.SetPlayerCharacter(joyId, inputY, inputX);

        if (Input.GetKeyDown(KeyCode.Return)) GameController.instance.ConfirmPlayer(2);
        else if (Input.GetKeyDown(KeyCode.Space)) GameController.instance.ConfirmPlayer(1);
    }

    private void WASD()
    {
        if (Input.GetKeyDown(KeyCode.W))
        {
            inputY = -1;
            joyId = 1;
            isP1 = true;
            isP2 = false;
        }
        else if (Input.GetKeyDown(KeyCode.S))
        {
            inputY = 1;
            joyId = 1;
            isP1 = true;
            isP2 = false;
        }
        
        if (Input.GetKeyDown(KeyCode.A))
        {
            inputX = -1;
            joyId = 1;
            isP1 = true;
            isP2 = false;
        }
        else if (Input.GetKeyDown(KeyCode.D))
        {
            inputX = 1;
            joyId = 1;
            isP1 = true;
            isP2 = false;
        }
    }

    private void Arrows()
    {
        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            inputY = -1;
            joyId = 2;
            isP2 = true;
            isP1 = false;
        }
        else if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            inputY = 1;
            joyId = 2;
            isP2 = true;
            isP1 = false;
        }

        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            inputX = -1;
            joyId = 2;
            isP2 = true;
            isP1 = false;
        }
        else if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            inputX = 1;
            joyId = 2;
            isP2 = true;
            isP1 = false;
        }
    }
}
