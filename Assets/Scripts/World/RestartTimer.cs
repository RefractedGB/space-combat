using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class RestartTimer : MonoBehaviour
{
    float Timer = 5;
    [SerializeField] private TextMeshProUGUI RestartText;
    void Update()
    {
        //Count down, change the text on the text mesh to match the timer, then reload the scene when the timer reaches 0
        Timer -= Time.deltaTime;
        RestartText.text = "Restart in " + Mathf.Round(Timer);

        if (Timer <= 0)
        {
            SceneManager.LoadScene(0); //There is only one scene in the whole game so it is safe to call 0
        }
    }
}