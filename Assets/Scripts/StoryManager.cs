
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class StoryManager : MonoBehaviour
{
    [Header("Story UI")]
    public TMP_Text titleText;
    public TMP_Text storyText;

    public Button choiceButton1;
    public Button choiceButton2;
    public GameObject quitButton;

    [Header("Background Images")]
    public Image backgroundImage;

    public Sprite salemBackground;
    public Sprite travelerBackground;
    public Sprite voicesBackground;
    public Sprite gatheringBackground;

    [Header("Ending Backgrounds")]
    public Sprite goodEndingBackground;
    public Sprite badEndingBackground;

    [Header("Fade Transition")]
    public Image fadeOverlay;
    public float fadeDuration = 3.0f;

    private int scene = 0;
    private int trust = 0;
    private bool isTransitioning = false;

    void Start()
    {
        // connect the choice buttons
        choiceButton1.onClick.AddListener(() => Choose(false));
        choiceButton2.onClick.AddListener(() => Choose(true));

        // hide the quit button at the beginning
        if (quitButton != null)
            quitButton.SetActive(false);

        // initialize the fade overlay
        if (fadeOverlay != null)
        {
            fadeOverlay.color = new Color(0f, 0f, 0f, 0f);
            fadeOverlay.raycastTarget = false;
            fadeOverlay.gameObject.SetActive(true);
        }

        // display the opening scene
        ShowScene();
    }

    void Choose(bool trustingChoice)
    {
        // prevent choices during transitions
        if (isTransitioning)
            return;

        StartCoroutine(TransitionScene(trustingChoice));
    }

    IEnumerator TransitionScene(bool trustingChoice)
    {
        isTransitioning = true;

        // disable buttons during transition
        choiceButton1.interactable = false;
        choiceButton2.interactable = false;

        // fade to black
        yield return StartCoroutine(Fade(0f, 1f));

        // update trust score during story choices only
        if (scene >= 1 && scene <= 3 && trustingChoice)
            trust++;

        // move to the next scenario
        scene++;
        ShowScene();

        // fade into the new scenario
        yield return StartCoroutine(Fade(1f, 0f));

        // re-enable buttons if the story is not finished
        if (scene <= 3)
        {
            choiceButton1.interactable = true;
            choiceButton2.interactable = true;
        }

        isTransitioning = false;
    }

    IEnumerator Fade(float startAlpha, float endAlpha)
    {
        // skip fading if no overlay is assigned
        if (fadeOverlay == null)
            yield break;

        float elapsed = 0f;
        Color color = fadeOverlay.color;

        // prevent division by zero
        float duration = Mathf.Max(0.01f, fadeDuration);

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(elapsed / duration);

            color.a = Mathf.Lerp(startAlpha, endAlpha, t);
            fadeOverlay.color = color;

            yield return null;
        }

        // finish at the exact alpha
        color.a = endAlpha;
        fadeOverlay.color = color;
    }

    void ShowScene()
    {
        // show choice buttons by default
        choiceButton1.gameObject.SetActive(true);
        choiceButton2.gameObject.SetActive(true);

        switch (scene)
        {
            case 0:
                SetBackground(salemBackground);

                titleText.text = "Leaving Salem";

                storyText.text =
                    "The sun begins to disappear behind the rooftops of Salem. As you prepare to leave, your wife, Faith, gently grabs your arm." +
                   "\n\n\"Must you leave tonight? Something about this evening troubles me.\"" +
                    "\n\nYou reassure her that you will return by morning. As you approach the forest, you glance back one last time. Her pink ribbons flutter in the evening breeze." +
                    "\n\nYou have made a promise to return, but something deep within the forest calls to you";

                SetChoices("Enter the Forest", "");
                break;

            case 1:
                SetBackground(travelerBackground);

                titleText.text = "The Mysterious Traveler";

                storyText.text =
                    "As you venture deeper into the forest, an unfamiliar man emerges from the shadows. His walking staff resembles a twisting serpent." +
                    "\n\n\"You are late, Goodman Brown. Your father and grandfather were far more punctual.\"" +
                    "\n\nYou stop in disbelief. Your family has always been respected for its religious devotion." +
                    "\n\nThe stranger smiles, claiming that your ancestors were not nearly as righteous as you believed." +
                    "\n\nCould everything you know about your family be a lie?";

                SetChoices(
                    "Accept the stranger's claim",
                    "Question his intentions"
                );
                break;

            case 2:
                SetBackground(voicesBackground);

                titleText.text = "Voices in the Forest";

                storyText.text =
                    "As you continue through the forest, the sound of " +
                    "approaching footsteps forces you to hide behind a tree.\n\n" +

                    "Two familiar voices break the silence. You recognize " +
                    "them as the minister and Deacon Gookin, men you have " +
                    "respected your entire life.\n\n" +

                    "They speak quietly of a mysterious gathering deeper " +
                    "within the forest. Their conversation sends a chill " +
                    "down your spine.\n\n" +

                    "Why would such righteous men be wandering through " +
                    "the forest at this hour?\n\n" +

                    "You begin to question everything you have been taught, " +
                    "but you have only heard fragments of their conversation.";

                SetChoices(
                    "Assume they are hiding something evil",
                    "Withhold judgment until you know more"
                );
                break;

            case 3:
                SetBackground(gatheringBackground);

                titleText.text = "The Gathering";

                storyText.text =
                    "A strange red glow illuminates the forest ahead. " +
                    "As you approach, you discover a gathering of people " +
                    "surrounding a blazing fire.\n\n" +

                    "You recognize your neighbors, religious leaders, " +
                    "and others you once believed were righteous. " +
                    "Among them stands a woman who appears to be Faith, your wife.\n\n" +

                    "A mysterious voice echoes through the gathering.\n\n" +

                    "\"Look around you, Goodman Brown. Are these not " +
                    "the people you have trusted your entire life?\"\n\n" +

                    "Your heart races as everything you once believed " +
                    "begins to crumble. Yet something feels unnatural. " +
                    "Could this be a nightmare, or have you finally " +
                    "discovered the truth?\n\n" +

                    "You must decide what to believe.";

                SetChoices(
                    "Accept that everyone is corrupt",
                    "Refuse to judge without certainty"
                );
                break;

            default:
                ShowEnding();
                break;
        }
    }

    void SetBackground(Sprite newBackground)
    {
        // update the background image
        if (backgroundImage != null && newBackground != null)
        {
            backgroundImage.sprite = newBackground;
        }
    }

    void SetChoices(string first, string second)
    {
        // update first button
        choiceButton1.GetComponentInChildren<TMP_Text>().text = first;

        // show second button only when needed
        bool hasSecond = !string.IsNullOrEmpty(second);

        choiceButton2.gameObject.SetActive(hasSecond);

        if (hasSecond)
        {
            choiceButton2.GetComponentInChildren<TMP_Text>().text = second;
        }
    }

    void ShowEnding()
    {
        // choose ending based on trust
        if (trust >= 2)
        {
            // display the good ending background
            SetBackground(goodEndingBackground);

            titleText.text = "A Different Path";

            storyText.text =
                "Brown returns to Salem uncertain of " +
                "what he witnessed. Instead of judging " +
                "everyone, he chooses to trust again.";
        }
        else
        {
            // display the bad ending background
            SetBackground(badEndingBackground);

            titleText.text = "A Life of Suspicion";

            storyText.text =
                "Brown returns to Salem convinced " +
                "that everyone is corrupt. His distrust " +
                "leaves him isolated and unhappy.";
        }

        // hide choice buttons
        choiceButton1.gameObject.SetActive(false);
        choiceButton2.gameObject.SetActive(false);

        // show the main menu button
        if (quitButton != null)
            quitButton.SetActive(true);
    }

    public void ReturnToMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void QuitGame()
    {
        // close the application
        Application.Quit();

#if UNITY_EDITOR
        // stop play mode in the unity editor
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
