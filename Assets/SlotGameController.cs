using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class SlotGameController : MonoBehaviour
{
    public Reel[] reels;
    public Button spinButton; 
    
    [Header("Handle Sprites")]
    public Sprite handleUp;   
    public Sprite handleDown; 

    [Header("Win Effects")]
    public GameObject jackpotGlow; 
    public Text winText; 

    private Image handleImage;

    void Start()
    {
        if (spinButton != null)
            handleImage = spinButton.GetComponent<Image>();
            
        if (jackpotGlow != null)
            jackpotGlow.SetActive(false);
    }

    public void OnSpinClick()
    {
        StartCoroutine(StartSpinning());
    }

    IEnumerator StartSpinning()
    {
        spinButton.interactable = false;
        if (jackpotGlow != null) jackpotGlow.SetActive(false); 

        
        if (handleImage != null) handleImage.sprite = handleDown;

        //  Start Reels
        for (int i = 0; i < reels.Length; i++)
        {
            StartCoroutine(reels[i].SpinReel(2f + i, 1500f));
        }

        yield return new WaitForSeconds(0.3f);
        if (handleImage != null) handleImage.sprite = handleUp;

        // Wait for reels to stop
        yield return new WaitForSeconds(4.2f);

        CheckWin();
        spinButton.interactable = true;
    }

    void CheckWin()
    {
        string s1 = reels[0].GetCentralSymbolName();
        string s2 = reels[1].GetCentralSymbolName();
        string s3 = reels[2].GetCentralSymbolName();

        if (s1 == s2 && s2 == s3)
        {
            Debug.Log("JACKPOT!");
            StartCoroutine(JackpotFlicker()); 
        }
    }

    IEnumerator JackpotFlicker()
    {
        
        for (int i = 0; i < 6; i++)
        {
            jackpotGlow.SetActive(true);
            yield return new WaitForSeconds(0.2f);
            jackpotGlow.SetActive(false);
            yield return new WaitForSeconds(0.2f);
        }
        jackpotGlow.SetActive(true); 
    }
}