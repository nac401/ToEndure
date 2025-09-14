using UnityEngine;

public class TutorialScript : MonoBehaviour
{
    [SerializeField] private TypingManager typingManager;
    [SerializeField] private GameObject[] tutorialSlides;
    private int tutorialIndex = 0;

    private void Start()
    {
        foreach (GameObject slide in tutorialSlides)
        {
            slide.SetActive(false);
        }
        
        tutorialSlides[tutorialIndex].SetActive(true);
    }
    
    private void Update()
    {
        if (Input.anyKeyDown)
        {
            tutorialSlides[tutorialIndex].SetActive(false);
            tutorialIndex++;

            if (tutorialIndex >= tutorialSlides.Length)
            {
                TypingManager.Instance.tutorialFinished = true;
                return;
            }
            
            //go to next slide
            tutorialSlides[tutorialIndex].SetActive(true);
        }
    }
}
