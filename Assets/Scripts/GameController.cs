using UnityEngine;
using UnityEngine.UI;

public class GameController : MonoBehaviour
{
    private GameObject child1, child2;
    private int p1i, p1j, p2i, p2j;
    private GameObject[,] charGrid;
    private Image[,] btnGrid;
    [SerializeField] private GameObject p1Box, p2Box;
    [SerializeField] private int colums, rows;
    [SerializeField] private GameObject[] characters;
    [SerializeField] private Image[] buttons;
    [SerializeField] private Sprite p1Selected, p2Selected, empty;

    public static GameController instance;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        p1i = 0; 
        p1j = 0;
        p2i = 0; 
        p2j = 1;

        charGrid = new GameObject[rows, colums];
        btnGrid = new Image[rows, colums];

        int k = 0;
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < colums; j++)
            {
                charGrid[i, j] = characters[k];
                btnGrid[i, j] = buttons[k];
                k++;
            }
        }

        child1 = Instantiate(charGrid[p1i, p1j]);
        child1.transform.SetParent(p1Box.transform);
        child1.transform.localPosition = new Vector3(0f, 0.6f, 0f);
        child1.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
        SetPlayerCharacter(1, p1i, p1j);

        child2 = Instantiate(charGrid[p2i, p2j]);
        child2.transform.SetParent(p2Box.transform);
        child2.transform.localPosition = new Vector3(0f, 0.6f, 0f);
        child2.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
        SetPlayerCharacter(2, p2i, p2j);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SetPlayerCharacter(int joyId, int i, int j)
    {
        if (joyId == 1) SetP1Char(i, j);
        else SetP2Char(i, j);
    }

    public void SetP1Char(int i, int j)
    {
        int x = p1i, y = p1j;
        p1i += i;
        p1i = p1i >= rows ? rows - 1 : p1i < 0 ? 0 : p1i;
        p1j += j;
        p1j = p1j >= colums ? colums - 1 : p1j < 0 ? 0 : p1j;
        if (p1i == p2i && p1j == p2j)
        {
            p1i = x;
            p1j = y;
            return;
        }
        btnGrid[x, y].sprite = empty;
        btnGrid[p1i, p1j].sprite = p1Selected;
        Destroy(child1);
        child1 = Instantiate(charGrid[p1i, p1j]);
        child1.transform.SetParent(p1Box.transform);
        child1.transform.localPosition = new Vector3(0f, 0.6f, 0f);
        child1.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
    }

    public void SetP2Char(int i, int j)
    {
        int x = p2i, y = p2j;
        p2i += i;
        p2i = p2i >= rows ? rows - 1 : p2i < 0 ? 0 : p2i;
        p2j += j;
        p2j = p2j >= colums ? colums - 1 : p2j < 0 ? 0 : p2j;
        if (p2i == p1i && p2j == p1j)
        {
            p2i = x;
            p2j = y;
            return;
        }
        btnGrid[x, y].sprite = empty;
        btnGrid[p2i, p2j].sprite = p2Selected;
        Destroy(child2);
        child2 = Instantiate(charGrid[p2i, p2j]);
        child2.transform.SetParent(p2Box.transform);
        child2.transform.localPosition = new Vector3(0f, 0.6f, 0f);
        child2.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
    }

    public void ConfirmPlayer(int joyId)
    {
        if (joyId == 1)
        {
            Debug.Log("Player 1 selected character at: " + p1i + ", " + p1j);
        }
        else
        {
            Debug.Log("Player 2 selected character at: " + p2i + ", " + p2j);
        }
    }
}
