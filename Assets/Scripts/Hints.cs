using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Hints {
    public TextAsset textAsset;
    public int maxHintIndexRevealed = -1;
    
    private string[] hintStrings; // one hint per line, regardless of how many text boxes the hint takes up
    
    private string[] HintStrings() {
        if(hintStrings == null) { // lazy initialization
            hintStrings = textAsset.text.Trim().Split('\n');
        }
        return hintStrings;
    }

    public string GetHint(int i) {
        return GetHintInternal(i, false);
    }
    // Peek at Hint #i without updating the maxHintIndexRevealed
    public string PeekHint(int i) {
        return GetHintInternal(i, true);
    }

    public int TotalHintCount() {
        return HintStrings().Length;
    }

    public bool IsThereANextHint(int hintIndex) {
        return hintIndex < TotalHintCount()-1;
    }

    public bool HaveIAlreadySeen(int hintIndex) {
        return hintIndex <= maxHintIndexRevealed;
    }

    // overwrites the hint at hintIndex with newHint
    public void ReplaceHint(int hintIndex, string newHint) {
        HintStrings()[hintIndex] = newHint;
    }

    private string GetHintInternal(int i, bool justPeeking) {
        if(i < 0 || i >= HintStrings().Length) {
            Debug.LogErrorFormat("Hint {0} out of bounds {1}", i, HintStrings().Length);
            return null;
        } else {
            if(i > maxHintIndexRevealed && !justPeeking) {
                maxHintIndexRevealed = i;
            }
            return HintStrings()[i];
        }
    }
}

