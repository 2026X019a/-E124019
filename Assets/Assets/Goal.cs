using UnityEngine;
using UnityEngine.UI;

public class Goal : MonoBehaviour
{
    public GameObject goalText;

    bool isGoal;

    void Start()
    {
        if (goalText != null)
        {
            goalText.SetActive(false);
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        ReachGoal(collision.gameObject);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        ReachGoal(collision.gameObject);
    }

    void ReachGoal(GameObject player)
    {
        if (isGoal || !player.CompareTag("Player"))
        {
            return;
        }

        isGoal = true;

        if (goalText != null)
        {
            goalText.SetActive(true);

            Text text = goalText.GetComponent<Text>();
            if (text != null)
            {
                text.text = "ゴール";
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
    }

    void OnGUI()
    {
        if (!isGoal || goalText != null)
        {
            return;
        }

        GUIStyle style = new GUIStyle(GUI.skin.label);
        style.fontSize = 64;
        style.alignment = TextAnchor.MiddleCenter;
        style.normal.textColor = Color.yellow;

        GUI.Label(new Rect(0, 0, Screen.width, Screen.height), "ゴール", style);
    }
}
