
using UnityEngine;
using UnityEngine.UI;

public class SelectedPetDisplay : MonoBehaviour
{
    public Image petImage;

    void Start()
    {
        if (ClickImageAnimation.SelectedPetImage != null)
        {
            petImage.sprite = ClickImageAnimation.SelectedPetImage;
            petImage.gameObject.SetActive(true);
        }
        else
        {
            Debug.LogError("No pet sprite was saved.");
        }
    }
}
