using UnityEngine;
using TMPro;

public class SurfaceText : MonoBehaviour
{
    public TextMeshProUGUI infoText;

    void OnCollisionEnter(Collision collision)
    {
        string tag = collision.gameObject.tag;

        switch (tag)
        {
            case "Alcatifa":
                infoText.text = "Chão: Alcatifa";
                break;
            case "Gelo":
                infoText.text = "Chão: Gelo";
                break;
            case "Saltitante":
                infoText.text = "Chão: Saltitante";
                break;
        }
    }
}

