
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class ClickImageAnimation : MonoBehaviour
{
    [Header("Pet Buttons")]
    public Button[] dogs = new Button[10];
    public Button[] cats = new Button[10];

    [Header("Animation Images - With Frame")]
    public Sprite[] dogImages = new Sprite[10];
    public Sprite[] catImages = new Sprite[10];

    [Header("Original Pet Sprites - No Frame")]
    public Sprite[] dogOriginalSprites = new Sprite[10];
    public Sprite[] catOriginalSprites = new Sprite[10];

    [Header("Animation")]
    public Animator animator;
    public Image animatedPetImage;

    [Header("Action Buttons")]
    public Button selectNowButton;
    public Button closeButton;

    public string nextSceneName = "PetCareScene";

    public static Sprite SelectedPetImage;

    private int selectedPetIndex = -1;
    private bool selectedPetIsDog = true;
    private bool isPlaying = false;

    void Start()
    {
        animatedPetImage.gameObject.SetActive(false);
        selectNowButton.gameObject.SetActive(false);
        closeButton.gameObject.SetActive(false);

        animator.enabled = false;

        selectNowButton.onClick.AddListener(SelectNow);
        closeButton.onClick.AddListener(CloseSelection);

        Debug.Log("Dog buttons: " + dogs.Length);
Debug.Log("First dog button: " +
    (dogs.Length > 0 && dogs[0] != null
        ? dogs[0].name
        : "MISSING"));

        // Dog buttons
        for (int i = 0; i < dogs.Length; i++)
        {
            int index = i;

            if (dogs[index] != null)
            {
                dogs[index].onClick.AddListener(() =>
                {
                    ShowPetAnimation(index, true);
                });
            }
        }

        // Cat buttons
        for (int i = 0; i < cats.Length; i++)
        {
            int index = i;

            if (cats[index] != null)
            {
                cats[index].onClick.AddListener(() =>
                {
                    ShowPetAnimation(index, false);
                });
            }
        }
    }
   
void ShowPetAnimation(int index, bool isDog)
{
    if (isPlaying)
        return;

    selectedPetIndex = index;
    selectedPetIsDog = isDog;

    Sprite animationSprite = isDog
        ? dogImages[index]
        : catImages[index];

    if (animationSprite == null)
    {
        Debug.LogError("Missing animation sprite at index " + index);
        return;
    }

    animatedPetImage.sprite = animationSprite;
    animatedPetImage.gameObject.SetActive(true);

    selectNowButton.gameObject.SetActive(false);
    closeButton.gameObject.SetActive(true);

    animator.enabled = true;

    // Restart the selection animation
    animator.Play("selection", 0, 0f);

    isPlaying = true;

    Debug.Log("Dog/cat clicked. Animation started.");
}



    void Update()
    {
        if (!isPlaying)
            return;

        AnimatorStateInfo state =
            animator.GetCurrentAnimatorStateInfo(0);

        if (!animator.IsInTransition(0)
            && state.IsName("selection")
            && state.normalizedTime >= 1f)
        {
            isPlaying = false;
            selectNowButton.gameObject.SetActive(true);

            Debug.Log("Animation finished. Press Select Now.");
        }
    }

    public void SelectNow()
    {
        if (isPlaying || selectedPetIndex < 0)
        {
            Debug.LogWarning("Please click a pet and wait for its animation.");
            return;
        }

        if (selectedPetIsDog)
        {
            if (selectedPetIndex >= dogOriginalSprites.Length)
                return;

            SelectedPetImage = dogOriginalSprites[selectedPetIndex];
        }
        else
        {
            if (selectedPetIndex >= catOriginalSprites.Length)
                return;

            SelectedPetImage = catOriginalSprites[selectedPetIndex];
        }

        if (SelectedPetImage == null)
        {
            Debug.LogError(
                "Original sprite is missing for index: " + selectedPetIndex);
            return;
        }

        Debug.Log("Selected pet saved: " + SelectedPetImage.name);

        SceneManager.LoadScene(nextSceneName);
    }

    public void CloseSelection()
    {
        isPlaying = false;
        animator.enabled = false;

        animatedPetImage.sprite = null;
        animatedPetImage.gameObject.SetActive(false);

        selectNowButton.gameObject.SetActive(false);
        closeButton.gameObject.SetActive(false);

        selectedPetIndex = -1;

        Debug.Log("Pet selection closed.");
    }
}
