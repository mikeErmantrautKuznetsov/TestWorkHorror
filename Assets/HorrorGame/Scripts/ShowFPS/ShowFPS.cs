using TMPro;
using UnityEngine;

public class ShowFPS : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI fpsText;

    private void Update()
    {
        FPSReal();
    }

    private void FPSReal()
    {
        float fps = 1.0f / Time.deltaTime;
        fpsText.text = "FPS: " + Mathf.Ceil(fps).ToString();
    }
}
