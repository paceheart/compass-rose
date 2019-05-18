using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InitializeTextFromTextAsset : MonoBehaviour {

    public TextAsset textAsset;
    
	// Use this for initialization that doesn't depend on other objects
	void Awake () {
        Text textBox = GetComponent<Text>();
        textBox.text = textAsset.text;
	}
	
	// Use this for initialization that depends on other objects
	void Start () {
	}
	
}
