using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using System.IO;

public class UIController : MonoBehaviour {

    // Constants
    public string version;
    public string rootDir = "c:/Users/Pace/Documents/Unity/Compass Rose/";
    public int captionFontSize = 24;
    public Color captionColor;
    public Color captionBoxColor;
    public float captionHowFarFromScreenBottom = 0.07f; // expressed as a fraction of the screen height. should avoid overlapping the southern doors of Green Glass Door
    private GUIStyle captionStyle;
    private int captionBoxXPadding = 9;
    private int captionBoxYPadding = 7;
    public DialogueBox dialogueBox;
    public DialogueBox hintBox;
    public Button soundButton;
    public Button captionButton;
    public Button hintButton;
    public Button quitButton;
    public Button previousHintButton;
    public Button nextHintButton;
    public Button yesButton;
    public Text yesText;
    public Button noButton;
    public Text noText;
    public Sprite reviewNextHintSprite;
    public Sprite unlockNextHintSprite;
    public Sprite noisySpeakerSprite;
    public Sprite mutedSpeakerSprite;
    private Color activeButtonColor = new Color32(255,255,255,212);
    private Color inactiveButtonColor = new Color32(160,160,160,212);
    private Color disabledButtonColor = new Color32(160,160,160,160); // not interactable
    private Color highlightedYesNoButtonColor = Color.yellow;
    public AudioClip soundIsNowEnabledSound;
    public AudioClip doYouWantToQuitSound;
    public AudioClip hintBoxDismissSound;
    public float volume = 0.1f; // everything except soundIsNowEnabledSound respects this
    public AudioSource audioSource;
    public AudioSource endingMusicAudioSource;
    public AudioClip discretionMusic;
    public TileController tileController;
    public RoseController rose;
    public string firstHintAreYouSure; // [Are you sure you want a hint?]
    public string middleHintAreYouSure; // [Are you sure you want another hint? Overusing hints can spoil your experience.]
    public string lastHintAreYouSure; // [Are you sure you want the solution? It's a spoiler.]
    public float creditsStopRollingAtY;
    public float discretionLyricsPauseAfter;
    public float discretionLyricsPauseForHowLong;
    public Font pixelFont;

    // Variables
    public bool soundEnabled = true;
    public bool captionsEnabled = true;
    public float captionVisibleTime = 2;
    public float captionFadeTime = 0.1f;
    private string previousCaption;
    private float previousCaptionTime = 0;
    private string currentCaption;
    private float currentCaptionTime = 0;
    public int currentHintIndex = -1;
    private string queuedActionString;
    public bool awaitingHintAreYouSureConfirmation = false;
    public bool awaitingQuitAreYouSureConfirmation = false;
    public bool youWon = false;
    public Text creditsRolling;
    public float creditsSpeed = 0.5f;
    public int creditsHurryUpMultiplier = 4;

    /// 
    /// Initialization
    /// 
    
	// Use this for initialization that depends on other objects
	void Start () {
        tileController.bravelyRunAwayTextBox.gameObject.SetActive(false);
		foreach(Text textBox in GameObject.FindObjectsOfType<Text>()) {
            textBox.text = textBox.text.Replace("$version", version);
        }
        captionStyle = new GUIStyle();
        captionStyle.normal.textColor = Color.white;
        captionStyle.normal.background = Texture2D.whiteTexture;
        captionStyle.fontSize = captionFontSize;
        captionStyle.fontStyle = FontStyle.Bold;
        captionStyle.alignment = TextAnchor.LowerCenter;
        captionStyle.padding = new RectOffset(captionBoxXPadding, captionBoxXPadding, captionBoxYPadding, captionBoxYPadding);

        DialogueBoxDismiss();
        HintBoxDismiss(false);
        if(tileController.debugMode) {
            hintBox.defaultCharSpeed = 0;
        }
        pixelFont.material.mainTexture.filterMode = FilterMode.Point; // this makes the pixel font not blurry
        #if (UNITY_STANDALONE)
           quitButton.gameObject.SetActive(true);
        #elif (UNITY_WEBGL)
           quitButton.gameObject.SetActive(false);
           float x = quitButton.image.sprite.rect.width * 1.3f;
           TranslateX(hintButton.transform, x);
           TranslateX(captionButton.transform, x);
           TranslateX(soundButton.transform, x);
        #endif
	}
	
    /// 
    /// Main
    /// 
    
	// Update is called once per frame
	void Update () {
        currentCaptionTime -= Time.deltaTime;
        previousCaptionTime -= Time.deltaTime;
        if(!awaitingHintAreYouSureConfirmation) {
            UpdateHUDHintButton();
        }
        if(!PossiblyPerformButtonAction()) {
            rose.PossiblyHandleRoseInput();
        }
        if(creditsRolling != null){
            RollCredits();
        }
	}

    void OnGUI() {
        CaptionGUI();
	}

    public void QueueButtonAction(string actionString) {
        //Debug.LogFormat("Queueing {0}", actionString);
        queuedActionString = actionString;
    }

    public bool PossiblyPerformButtonAction() {
        if(queuedActionString == null) {
            return false;
        } else {
            //Debug.Log(queuedActionString);
            switch(queuedActionString) {
                case "SoundButtonClick": SoundButtonClick(); break;
                case "CaptionButtonClick": CaptionButtonClick(); break;
                case "HUDHintButtonClick": HUDHintButtonClick(); break;
                case "QuitButtonClick": QuitButtonClick(); break;
                case "PreviousHintButtonClick": PreviousHintButtonClick(); break;
                case "NextHintButtonClick": NextHintButtonClick(); break;
                case "YesButtonClick": YesButtonClick(); break;
                case "NoButtonClick": NoButtonClick(); break;
                default: Debug.LogErrorFormat("Unknown button action {0}", queuedActionString); break;
            }
        }
        queuedActionString = null;
        return true;
    }

    /// 
    /// Captions
    ///

    void CaptionGUI() {
        float captionCenterX = Screen.width / 2;
        float captionCenterY = Screen.height * (1 - captionHowFarFromScreenBottom);
        if(currentCaptionTime > 0) {
            string captionToDisplay = StyleCaption(currentCaption, currentCaptionTime);
            if (previousCaptionTime > 0) {
                captionToDisplay = StyleCaption(previousCaption, previousCaptionTime) + "\n" + captionToDisplay;
            }
            PaceUtils.GUIAutoSizedTextBox(captionCenterX, captionCenterY, 0, 0, captionToDisplay, captionStyle, captionBoxColor);
        }
    }

    private void CaptionButtonClick() {
        if(youWon) return;
        captionsEnabled = !captionsEnabled;
        if(captionsEnabled) {
            captionButton.image.color = activeButtonColor;
            SetOnlyCaption("Subtitles are now on.");
        } else {
            SetOnlyCaption("Subtitles are now off.");
            captionButton.image.color = inactiveButtonColor;
        }
    }
    
    void SetCurrentCaption(string caption) {
        SetCurrentCaption(caption, captionVisibleTime);
    }
    void SetCurrentCaption(string caption, float captionTime) {
        previousCaption = currentCaption;
        previousCaptionTime = currentCaptionTime;
        currentCaption = caption;
        currentCaptionTime = captionTime;
    }

    // Clears the previous caption, then sets the current caption.
    void SetOnlyCaption(string caption) {
        currentCaptionTime = -1; // clear out previous caption, if any
        SetCurrentCaption(caption);
    }

    string StyleCaption(string caption, float captionTime) {
        Color possiblyFadingColor = captionColor;
        float alpha = 1;
        if(captionTime < captionFadeTime) {
            alpha = captionTime / captionFadeTime;
        }
        possiblyFadingColor.a = alpha;
        string colorString = ColorUtility.ToHtmlStringRGBA(possiblyFadingColor);
        return String.Format("<color=#{0}>{1}</color>",
                             colorString, caption);
    }

    /// 
    /// Sound
    /// 
    
    private void SoundButtonClick() {
        soundEnabled = !soundEnabled;
        if(soundEnabled) {
            soundButton.image.color = activeButtonColor;
            soundButton.image.sprite = noisySpeakerSprite;
            audioSource.volume = 1;
            endingMusicAudioSource.volume = 1;
            if(!youWon) {
                PlayOneShot(soundIsNowEnabledSound, audioSource);
            }
        } else {
            soundButton.image.color = inactiveButtonColor;
            soundButton.image.sprite = mutedSpeakerSprite;
            audioSource.volume = 0;
            endingMusicAudioSource.volume = 0; // the entire point of this is to silence the music during the end credits
        }
    }

    /// 
    /// Quit
    /// 

    private void QuitButtonClick() {
        if(!youWon) {
            PopUpQuitAreYouSure();
        } else {
            QuitNow();
        }
    }

    private void PopUpQuitAreYouSure() {
        SetQuitYesNoMode(true);
        hintBox.PopUp("[Are you sure you want to quit the game?]", "[Are You Sure?]", tileController.TextBoxWorldPosition(), true);
        audioSource.PlayOneShot(doYouWantToQuitSound, volume);
    }

    private void QuitNow() {
        Debug.Log("Quitting...");
        #if (UNITY_EDITOR)
            UnityEditor.EditorApplication.isPlaying = false;
        #elif (UNITY_STANDALONE)
            Application.Quit();
        #elif (UNITY_WEBGL)
            Application.OpenURL("about:blank");
        #endif
    }    
    
    ///
    /// Hints
    ///

    private void HUDHintButtonClick() {
        if(youWon) return;
        if(IsATextBoxActive()) { // if a text box is already active, this counts as clicking its ? (new hint) button...
            // ... but only if it's the "get a new hint" next button (?), not the "review next hint" right-arrow button
            if(nextHintButton.IsActive() && nextHintButton.image.sprite == unlockNextHintSprite) {
                NextHintButtonClick();
            } else {
                AdvanceExistingTextBox();
            }
        } else {
            UpdateCurrentHintIndex();
            if(currentHintIndex == -1) {
                if(tileController.UseAreYouSureHintConfirmation()) {
                    PopUpHintAreYouSure(tileController.BranchSpecificHints(), 0);
                } else {
                    DisplayHint(tileController.BranchSpecificHints(), 0);
                }
            } else {
                DisplayHint(tileController.BranchSpecificHints(), currentHintIndex);
            }
        }
    }

    private void UpdateCurrentHintIndex() {
        currentHintIndex = tileController.BranchSpecificHints().maxHintIndexRevealed;
        //Debug.LogFormat("Resetting currentHintIndex to {0}", currentHintIndex);
    }
    
    private void UpdateHUDHintButton() {
        if(IsAnyHintAvailable() && tileController.roseHasSaidHi && !tileController.IsFalling() && !tileController.introMode && !youWon) {
            hintButton.interactable = true;
            if(IsAnyNewHintAvailable()) {
                hintButton.image.color = activeButtonColor;
            } else {
                hintButton.image.color = inactiveButtonColor;
            }
        } else {
            hintButton.interactable = false;
            hintButton.image.color = disabledButtonColor;
        }
    }

    private void PreviousHintButtonClick() {
        if(awaitingHintAreYouSureConfirmation) {
            // Clicking on anything other than [Yes] counts as [No]
            SetHintYesNoMode(false);
        }
        Hints hints = tileController.BranchSpecificHints();
        //Debug.LogFormat("{0}, prev -> {1}", currentHintIndex, currentHintIndex-1);
        DisplayHint(hints, --currentHintIndex);
    }

    private void NextHintButtonClick() {
        Hints hints = tileController.BranchSpecificHints();
        if(!awaitingHintAreYouSureConfirmation) {
            // if(!hintBox.completed) {
            //     AdvanceExistingHintBox();
            // } else {
                if(hints.HaveIAlreadySeen(currentHintIndex+1) || !tileController.UseAreYouSureHintConfirmation()) {
                    //Debug.LogFormat("{0}, next -> {1}", currentHintIndex, currentHintIndex+1);
                    DisplayNextHint();
                } else {
                    PopUpHintAreYouSure(hints, currentHintIndex+1);
                }
//            }
        } 
    }

    private void DisplayNextHint() {
        SetHintYesNoMode(false);
        Hints hints = tileController.BranchSpecificHints();
        DisplayHint(hints, ++currentHintIndex);
    }

    private void SetQuitYesNoMode(bool enable) {
        SetYesNoMode(enable, false);
    }
    private void SetHintYesNoMode(bool enable) {
        SetYesNoMode(false, enable);
    }
    private void SetYesNoMode(bool enableQuit, bool enableHint) {
        awaitingQuitAreYouSureConfirmation = enableQuit;
        awaitingHintAreYouSureConfirmation = enableHint;
        bool enable = enableQuit || enableHint;
        yesButton.gameObject.SetActive(enable);
        noButton.gameObject.SetActive(enable);
        if(enableQuit) {
            previousHintButton.gameObject.SetActive(false);
        }
        if(enableQuit || enableHint) {
            nextHintButton.gameObject.SetActive(false);
        } else {
            yesText.color = Color.white;
            noText.color = Color.white;
        }
    }

    private void DisplayHint(Hints hints, int hintIndex) {
        bool isReview = hints.HaveIAlreadySeen(hintIndex);
        string hint = hints.GetHint(hintIndex);
        UpdateHintBoxButtons(hints, hintIndex);
        hintBox.PopUp(hint, HintTitle(hintIndex), tileController.TextBoxWorldPosition(), isReview);
    }

    private string HintTitle(int hintIndex) {
        return tileController.HintHeaderForCurrentBranch(hintIndex);
    }

    // make the prev/next buttons appear or disappear
    private void UpdateHintBoxButtons(Hints hints, int hintIndex) {
        previousHintButton.gameObject.SetActive(currentHintIndex > 0);
        bool isThereANextHint = hints.IsThereANextHint(hintIndex);
        nextHintButton.gameObject.SetActive(isThereANextHint);
        if(!hints.HaveIAlreadySeen(hintIndex+1)) { // @todo consider && hintBox.IsOnLastPage(), plus another call to UpdateHintBoxButtons in AdvanceExistingHintBox, if I want to make the ? turn into a > if there's a next page of the current hint.
            nextHintButton.image.sprite = unlockNextHintSprite;
        } else {
            nextHintButton.image.sprite = reviewNextHintSprite;
        }
    }

    private void PopUpHintAreYouSure(Hints hints, int nextHintIndex) {
        SetHintYesNoMode(true);
        UpdateHintBoxButtons(hints, nextHintIndex-1);
        string areYouSureMessage = AreYouSureHintString(hints, nextHintIndex);
        hintBox.PopUp(areYouSureMessage, "[Are You Sure?]", tileController.TextBoxWorldPosition(), false);
    }

    private string AreYouSureHintString (Hints hints, int nextHintIndex) {
        if(nextHintIndex == 0) {
            return firstHintAreYouSure;
        } else if(nextHintIndex < hints.TotalHintCount()-1
                  || hints.TotalHintCount() == 2) { // @hack to make the last General Hint (Hub) not count as "the solution"
            return middleHintAreYouSure;
        } else {
            return lastHintAreYouSure;
        }
    }

    private bool HintBoxInterruptible() {
        return !awaitingHintAreYouSureConfirmation;
    }
        
    private bool IsAnyHintAvailable() {
        return tileController.SeenTrickiestRoomInThisBranch();
    }

    private bool IsAnyNewHintAvailable() {
        if(IsAnyHintAvailable()) {
            Hints hints = tileController.BranchSpecificHints();
            return hints.IsThereANextHint(hints.maxHintIndexRevealed);
        }
        return false;
    }
    
    private void HintBoxDismiss(bool playSound) {
        if(playSound) {
            audioSource.PlayOneShot(hintBoxDismissSound, volume);
        }
        previousHintButton.gameObject.SetActive(false);
        nextHintButton.gameObject.SetActive(false);
        SetHintYesNoMode(false);
        hintBox.Dismiss();
    }

    /// 
    /// Yes/No   
    /// 

    private void YesButtonClick() {
        if(awaitingHintAreYouSureConfirmation && hintBox.completed) {
            // Debug.LogFormat("{0}, yes -> {1}", currentHintIndex, currentHintIndex+1);
            DisplayNextHint();
        } 
        if(awaitingQuitAreYouSureConfirmation) {
            QuitNow();
        }
    }
    
    private void NoButtonClick() {
        HintBoxDismiss(true);
    }
    
    public void YesButtonPointerEnter() {
        yesText.color = highlightedYesNoButtonColor;
    }
    public void NoButtonPointerEnter() {
        noText.color = highlightedYesNoButtonColor;
    }
    public void YesButtonPointerExit() {
        yesText.color = Color.white;
    }
    public void NoButtonPointerExit() {
        noText.color = Color.white;
    }

    /// 
    /// Dialogue Box 
    /// 
    
    // Perform the appropriate action: PopUp, Interrupt, Interrupt, ..., Dismiss.
    // Return true if the dialogue box is still going, false if it has been dismissed.
    public bool CreateOrAdvanceDialogueBox(string str) {
        if(!IsATextBoxActive()) {
            dialogueBox.PopUp(str, tileController.TextBoxWorldPosition(), false);
            return true;
        } else {
            return dialogueBox.Interrupt();
        }
    }

    // Return true if the text box is still going, false if it has been dismissed.
    public bool AdvanceExistingTextBox() {
        if(awaitingHintAreYouSureConfirmation || awaitingQuitAreYouSureConfirmation) {
            // Clicking on anything other than [Yes] counts as [No]
            HintBoxDismiss(true);
            return false;
        } else {
            if(IsDialogueBoxActive()) {
                return AdvanceExistingDialogueBox();
            } else if(IsHintBoxActive()) {
                return AdvanceExistingHintBox();
            } else {
                return false;
            }
        }
    }

    private bool AdvanceExistingHintBox() {
        if(HintBoxInterruptible()) {
            //Debug.LogFormat("advance hintBox");
            //UpdateCurrentHintIndex();
            return hintBox.Interrupt();
        } else {
            return true;   
        }
    }
    
    private bool AdvanceExistingDialogueBox() {
        // Debug.LogFormat("advance dialogue");
        bool stillGoing = dialogueBox.Interrupt();
        if(!stillGoing) {
            tileController.NoteDialogueBoxCompleted();
        }
        return stillGoing;
    }

    public bool IsATextBoxActive() {
        return IsDialogueBoxActive() || IsHintBoxActive();
    }
    public bool IsDialogueBoxActive() {
        return dialogueBox.gameObject.activeInHierarchy;
    }
    public bool IsHintBoxActive() {
        return hintBox.gameObject.activeInHierarchy;
    }

    public void DialogueBoxDismiss() {
        dialogueBox.Dismiss();
    }

    /// 
    /// Audio
    /// 
    
    // @todo extension method
    public void PlayOneShot(CaptionedAudioClip cclip, AudioSource audioSource) {
        if(soundEnabled) {
            audioSource.volume = cclip.volume;
            audioSource.PlayOneShot(cclip.audioClip);
        }
        if(captionsEnabled) {
            SetCurrentCaption(cclip.caption);
        }
    }

    public void PlayOneShot(AudioClip clip, AudioSource audioSource) {
        UIController ui = this;
        if(ui.soundEnabled) {
            audioSource.PlayOneShot(clip);
        }
    }

    public void PlayLooped(CaptionedAudioClip cclip, AudioSource audioSource) {
        PlayLooped(cclip.audioClip, cclip.volume, audioSource);
        if(captionsEnabled) {
            SetCurrentCaption(cclip.caption);
        }
    }
    public void PlayLooped(AudioClip clip, float volume, AudioSource audioSource) {
        if(soundEnabled) {
            audioSource.clip = clip;
            audioSource.loop = true;
            audioSource.volume = volume;
            audioSource.Play();
        }
    }
    
    public void DelayThenPlayLooped(float delayInSeconds, AudioClip clip, float volume, AudioSource audioSource) {
        if(delayInSeconds > 0) {
            StartCoroutine(DelayThenPlayLoopedCoroutine(delayInSeconds, clip, volume, audioSource));
        } else {
            PlayLooped(clip, volume, audioSource);
        }
    }
    private IEnumerator DelayThenPlayLoopedCoroutine(float delayInSeconds, AudioClip clip, float volume, AudioSource audioSource) {
        yield return new WaitForSeconds(delayInSeconds);
        PlayLooped(clip, volume, audioSource);
        yield break;
    }

    ///
    /// Ending
    ///

    public void Win() {
        youWon = true;
        captionsEnabled = false;
        captionButton.image.color = inactiveButtonColor;
        hintButton.image.color = inactiveButtonColor;
        creditsRolling = tileController.endingTextBox;
        creditsSpeed = 0.4f;
    }
    
    public void BravelyRunAway() {
        youWon = true; // close enough
        captionsEnabled = false;
        captionButton.image.color = inactiveButtonColor;
        hintButton.image.color = inactiveButtonColor;
        creditsRolling = tileController.bravelyRunAwayTextBox;
        tileController.bravelyRunAwayTextBox.gameObject.SetActive(true);
        if(!tileController.debugMode) {
            creditsHurryUpMultiplier = 1; // the lyrics must sync with the song
        }
        PlayOneShot(discretionMusic, audioSource);
        StartCoroutine(DiscretionLyrics());
    }

    private IEnumerator DiscretionLyrics() {
        yield return new WaitForSeconds(discretionLyricsPauseAfter);
        // pause
        creditsRolling = null;
        yield return new WaitForSeconds(discretionLyricsPauseForHowLong);
        // start up again for the second verse!
        creditsRolling = tileController.bravelyRunAwayTextBox;
        creditsSpeed = 0.37f; // the second verse is a bit faster
        creditsStopRollingAtY = 15.795f;
    }
    
    private void RollCredits() {
        float speed = Input.GetMouseButton(0) ? creditsSpeed * creditsHurryUpMultiplier : creditsSpeed;
        float unitsToScroll = speed * Time.deltaTime;
        // Vector3 zeroPos = Camera.main.ScreenToWorldPoint(Vector3.zero);
        // Vector3 preferredHeightPos = Camera.main.ScreenToWorldPoint(new Vector3(0, creditsRolling.preferredHeight, 0));
        // Vector3 worldHeight = preferredHeightPos - zeroPos;
        // Vector3 scaledHeight = worldHeight * 1.1f;
        // float bottomY = creditsRolling.transform.position.y - scaledHeight.y; // - because we're using world Y
        if(tileController.debugMode) {
            Debug.LogFormat("y {0} stop at {1}", creditsRolling.transform.position.y, creditsStopRollingAtY);
        //     Debug.LogFormat("top edge {0}, worldHeight {1}, scaledHeight {2}, bottomY {3}", creditsRolling.transform.position.y, worldHeight, scaledHeight, bottomY);
        }
        if(creditsRolling.transform.position.y < creditsStopRollingAtY) {
            TranslateY(creditsRolling.transform, unitsToScroll);
            TranslateY(tileController.leftEndingTextBox.transform, unitsToScroll);
            TranslateY(tileController.rightEndingTextBox.transform, unitsToScroll);
        } else {
            creditsRolling = null;
        }
    }
    
    private void TranslateX(Transform t, float deltaX) {
        Vector3 pos = t.position;
        pos.x += deltaX;
        t.position = pos;
    }
    private void TranslateY(Transform t, float deltaY) {
        Vector3 pos = t.position;
        pos.y += deltaY;
        t.position = pos;
    }
    
}
