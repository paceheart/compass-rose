using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Based on Laik's code from https://answers.unity.com/questions/676760/scrolling-typewriter-effect.html
// This one anticipates word wrap and pre-wraps the words.
public class DialogueBox : MonoBehaviour {

    public GameObject container; // the container object that ought to appear and disappear as the dialogue box becomes active and inactive. Often contains an image of the dialogue box border, in addition to containing this.
    public float defaultCharSpeed = 0.03f; // the number of seconds each character takes to display
    public int spacePauseAmount = 3;
    public int commaPauseAmount = 6; // pauses only when followed by a space, also includes ':' and ';' and '-', trumps spacePauseAmount
    public int periodPauseAmount = 10; // pauses only when followed by a space, also includes '!' and '?', trumps spacePauseAmount
    public int newlinePauseAmount = 10;
    public bool completed = false; // is set to true once the last page of the dialogue has completely finished displaying
    public Image dialogueBoxBorder;
    public Sprite dialogueBoxTyping;
    public Sprite dialogueBoxWaiting1;
    public float waitingTime1; // how many seconds to leave dialogueBoxWaiting1 up before switching to dialogueBoxWaiting2
    public Sprite dialogueBoxWaiting2;
    public float waitingTime2; // how many seconds to leave dialogueBoxWaiting2 up before switching back to dialogueBoxWaiting1
    public AudioClip textBlip;
    public AudioClip textBlipRisingTone;
    public AudioClip textBlipFallingTone;
    public AudioClip textBlipVeryLowTone;
    public float textBlipVolume;
    private Color defaultColor = Color.white;
    private Color systemMessageColor = new Color32(255,60,60,255);
    
    public Text titleBox;
    public Text textBox;
    private RectTransform parentRect;
    private AudioSource audioSource;
    private UIController ui;

    public string[] textPages;
    private string[][] textWords; // textPages split into words by spaces
    public string[] currentWords;
    public int currentPage = 0;
    private bool inMiddleOfAPage = false;
    private char prevChar = (char)212;
    private char[] separatorChars = new char[] { '\n', '|' };
    public bool instacomplete;

	// Use this for initialization that doesn't depend on other objects
    void Awake() {
    }
    
	// Use this for initialization that depends on other objects
	void Start() {
        audioSource = GetComponent<AudioSource>();
        parentRect = GetComponent<RectTransform>();
        ui = FindObjectOfType<UIController>();
	}

    public void PopUp(string newlineSeparatedInput, string title, Vector2 worldPos, bool instacomplete) {
        titleBox.text = title;
        PopUp(newlineSeparatedInput, worldPos, instacomplete);
    }
    public void PopUp(string newlineSeparatedInput, string title, Vector2 worldPos) {
        titleBox.text = title;
        PopUp(newlineSeparatedInput, worldPos, false);
    }
    public void PopUp(string newlineSeparatedInput, Vector2 worldPos, bool instacomplete) {
        this.instacomplete = instacomplete;
        PopUp(newlineSeparatedInput, worldPos);
    }
    private void PopUp(string newlineSeparatedInput, Vector2 worldPos) {
        StopTextCoroutines();
        textPages = newlineSeparatedInput.Trim().Split(separatorChars);
        InitializeState();
        container.transform.position = worldPos;
        container.SetActive(true);
        PutTextInBox();
    }

    public bool IsOnLastPage() {
        return currentPage == textPages.Length - 1;
    }

    // either by typing, or immediately if instacomplete
    private void PutTextInBox() {
        if(instacomplete) {
            CompleteTextPage();
        } else {
            StartCoroutine(AnimateTextPage());
        }
    }

    // Finish this page if we're not done yet, or go to the next page if we are.
    // Return value is true until it reaches the very end, and false once the dialogue box is dismissed
    public bool Interrupt() {
        StopTextCoroutines();
        if(inMiddleOfAPage) {
            CompleteTextPage();
            return true;
        } else {
            if(!IsOnLastPage()) {
                currentPage++;
                PutTextInBox();
                return true;
            } else {
                // we're out of pages
                Dismiss();
                return false;
            }
        }
    }

    public void Dismiss() {
        StopTextCoroutines();
        container.SetActive(false);
    }

    private void StopTextCoroutines () {
        StopAllCoroutines();
    }
    
    private void NoteTyping(bool isTyping) {
        inMiddleOfAPage = isTyping;
        if(isTyping) {
            dialogueBoxBorder.sprite = dialogueBoxTyping;
        } else {
            if(IsOnLastPage()) {
                // If we're on the last page, wait statically instead of blinking the "next page" icon
                dialogueBoxBorder.sprite = dialogueBoxWaiting2;
            } else {
                StartCoroutine(AnimateWait());
            }
        }
    }

    IEnumerator AnimateWait() {
        while(true) {
            dialogueBoxBorder.sprite = dialogueBoxWaiting1;
            yield return new WaitForSeconds(waitingTime1);
            dialogueBoxBorder.sprite = dialogueBoxWaiting2;
            yield return new WaitForSeconds(waitingTime2);
        }
    }
    
    private void InitializeState() {
        ParseTextPages();
        currentPage = 0;
        completed = false;
        NoteTyping(true);
        prevChar = (char)212;
    }
	
    private void ParseTextPages() {
        int pageCount = textPages.Length;
        textWords = new string[pageCount][];
        for(int i = 0; i < pageCount; i++) {
            textWords[i] = textPages[i].Split(' ');
        }
    }
    
    IEnumerator AnimateTextPage() {
        NoteTyping(true);
        dialogueBoxBorder.sprite = dialogueBoxTyping;
        string page = textPages[currentPage] + ' '; // we have to handle spaces explicitly because Unity doesn't support StringSplitOptions
        string[] words = textWords[currentPage];
        currentWords = words;
        int visibleIndex = 0;
        bool isSystemMessage = page[0] == '[';
        for(int w = 0; w < words.Length; w++) {
            string word;
            if(w != words.Length - 1) {
                word = words[w] + ' '; // we have to handle spaces explicitly because Unity doesn't support StringSplitOptions
            } else {
                if(currentPage != textPages.Length - 1) {
                    word = words[w]; // exception: the very last word in each page already has a space appended to it, so don't append a second space
                } else {
                    word = words[w] + ' '; // we have to handle spaces explicitly because Unity doesn't support StringSplitOptions
                    // exception to the exception: the very last word in the very last page does not have a space appended to it
                }
            }
            for(int c = 0; c < word.Length; c++) {
                char nextChar = page[visibleIndex];
                string visibleText = page.Substring(0, visibleIndex);
                // preemptively word wrap by including the rest of the current word, but invisible
                string invisibleText = word.Substring(c);
                if(prevChar == ' ' || nextChar == ' '){
                    // between words is the simple case
                    textBox.text = visibleText;
                } else {
                    // in the middle of a word is the complex case, because we need to look ahead to anticipate word wrap
                    textBox.text = visibleText + "<color=#00000000>" + invisibleText + "</color>";
                }
                // if(!DoesTextFit()) {
                    
                // } else {
                    // Debug.LogFormat("prev {0} next {1}", prevChar, nextChar);
                    if(c > 0 && prevChar != ' ') {
                        // if the current word or the upcoming word ends with '!' or '?' or other exciting punctuation, say it in a rising tone
                        AudioClip charSound;
                        if(isSystemMessage) {
                            charSound = textBlipVeryLowTone;
                        } else {
                            bool up = (visibleIndex/20) % 2 == 0;
                            charSound = up ? textBlip : textBlipFallingTone;
                            if(GetHype(word)) {
                                charSound = textBlipRisingTone;
                            } else if(w+1 < words.Length) {
                                string nextWord = words[w+1];
                                if(GetHypeInAdvance(nextWord)) {
                                    charSound = textBlipRisingTone;
                                }
                            }
                        }
                        if(ui.soundEnabled) {
                            audioSource.PlayOneShot(charSound, textBlipVolume);
                        }
                    }
                    yield return new WaitForSeconds(CharSpeed(prevChar, nextChar));
                    prevChar = nextChar;
                    visibleIndex++;
            }
        }
        CompleteTextPage();
    }

    private bool GetHypeInAdvance(string word) {
        return GetHype(word, "!?");
    }
    private bool GetHype(string word) {
        return GetHype(word, "!?@#$%^&*()");
    }
    private bool GetHype(string word, string hypeChars) {
        int penultimateIndex = word.Length - 2;
        return hypeChars.IndexOf(word[word.Length - 1]) != -1 ||
            (penultimateIndex >= 0 && penultimateIndex < word.Length && hypeChars.IndexOf(word[penultimateIndex]) != -1);
    }

    private void CompleteTextPage() {
        textBox.text = textPages[currentPage];
        NoteTyping(false);
        if(currentPage == textPages.Length - 1) {
            completed = true;
        }
    }    
    
    // How long to pause after outputting prevChar and before outputting nextChar
    private float CharSpeed(char prevChar, char nextChar) {
        int multiplier = 1;
        if(nextChar == '\n' || nextChar == '\r') {
            multiplier = newlinePauseAmount;
        } else if(nextChar == ' ') {
            if(prevChar == ',' || prevChar == ':' || prevChar == ';' || prevChar == '-') {
                multiplier = commaPauseAmount;
            } else if(prevChar == '.' || prevChar == '?' || prevChar == '!') {
                multiplier = periodPauseAmount;
            } else {
                multiplier = spacePauseAmount;
            }
        }
        return defaultCharSpeed * multiplier;
    }

    // Return whether the text fits inside the bounds of the dialogue box
    // protected bool DoesTextFit() {
    //     float textHeight = LayoutUtility.GetPreferredHeight(textBox.rectTransform); //This is the height the text would LIKE to be
    //     float parentHeight = parentRect.rect.height; //This is the actual height of the text's parent container
    //     // Debug.LogFormat("desired {0} actual {1}", textHeight, parentHeight);
    //     return (textHeight < parentHeight);
    // }
    
}
