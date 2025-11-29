using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class Player : MonoBehaviour
{
    [SerializeField]
    private float speed = 50f;

    private Vector3 position;

    [SerializeField]
    private UIDocument UI;

    private Label Score;
    private Label GameOver;
    private Button StartGame;
    private Button newGame;
    private Button Exit;
    private VisualElement mainContainer;
    private VisualElement loseContainer;

    public bool isGameStart;

    private Rigidbody player;
    private int score = 0;

    // Flag to track if it's the first game
    public static bool firstGame = true;

    void Awake()
    {
        GetElementsAndAddMethods();
        player = GetComponent<Rigidbody>();

        if (!firstGame)
        {
            // If not first game, hide menu and auto-start
            mainContainer.style.display = DisplayStyle.None;
            isGameStart = true;
        }
    }

    void GetElementsAndAddMethods()
    {
        var root = UI.rootVisualElement;

        Score = root.Q<Label>("Score");
        GameOver = root.Q<Label>("GameOver");

        StartGame = root.Q<Button>("Start");
        newGame = root.Q<Button>("NewGame");
        Exit = root.Q<Button>("Exit");

        mainContainer = root.Q<VisualElement>("MainContainer");
        loseContainer = root.Q<VisualElement>("LoseContainer");

        if (StartGame != null)
        {
            StartGame.clicked += GameStart;
        }

        if (newGame != null)
        {
            newGame.clicked += newGameStart;
        }

        if (Exit != null)
        {
            Exit.clicked += ExitGame;
        }
    }

    void GameStart()
    {
        isGameStart = true;
        mainContainer.style.display = DisplayStyle.None;
        firstGame = false; // mark that first start has happened
    }

    void ExitGame()
    {
        Debug.Log("Exit Game");
        Application.Quit();
    }

    void newGameStart()
    {
        loseContainer.style.display = DisplayStyle.None;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void FixedUpdate()
    {
        if (isGameStart)
        {
            MovePlayer();
        }
    }

    void MovePlayer()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        position = new Vector3(h, 0f, v);
        player.AddForce(position * speed);

        if (player.position.y < -4)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    void OnTriggerEnter(Collider target)
    {
        if (target.gameObject.CompareTag("Coin"))
        {
            score++;
            if (Score != null)
                Score.text = "Score: " + score + "/12";

            if (score == 12)
            {
                GameOver.text = "You Win!";
                loseContainer.style.display = DisplayStyle.Flex;
                isGameStart = false;
            }

            target.gameObject.SetActive(false);
        }

        if (target.gameObject.CompareTag("Enemy"))
        {
            loseContainer.style.display = DisplayStyle.Flex;
            gameObject.SetActive(false);
        }
    }
}
