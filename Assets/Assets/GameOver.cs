using UnityEngine;

using UnityEngine.UI;



public class GameOver : MonoBehaviour

{

    public GameObject gameOverText;



    bool isGameOver;



    void Start()

    {

        if (gameOverText != null)

        {

            gameOverText.SetActive(false);

        }

    }



    void OnCollisionEnter2D(Collision2D collision)

    {

        GameOverPlayer(collision.gameObject);

    }



    void OnTriggerEnter2D(Collider2D collision)

    {

        GameOverPlayer(collision.gameObject);

    }



    void GameOverPlayer(GameObject player)

    {

        if (isGameOver || !player.CompareTag("Player"))

        {

            return;

        }



        isGameOver = true;



        if (gameOverText != null)

        {

            gameOverText.SetActive(true);



            Text text = gameOverText.GetComponent<Text>();

            if (text != null)

            {

                text.text = "ゲームオーバーだよ";

            }

        }



        PlayerMove playerMove = player.GetComponent<PlayerMove>();

        if (playerMove != null)

        {

            playerMove.enabled = false;

        }



        Rigidbody2D rb2d = player.GetComponent<Rigidbody2D>();

        if (rb2d != null)

        {

            rb2d.linearVelocity = Vector2.zero;

        }



        Debug.Log("ゲームオーバーだよ");

    }



    void OnGUI()

    {

        if (!isGameOver || gameOverText != null)

        {

            return;

        }



        GUIStyle style = new GUIStyle(GUI.skin.label);

        style.fontSize = 64;

        style.alignment = TextAnchor.MiddleCenter;

        style.normal.textColor = Color.red;



        GUI.Label(new Rect(0, 0, Screen.width, Screen.height), "ゲームオーバーだよ", style);

    }

}
