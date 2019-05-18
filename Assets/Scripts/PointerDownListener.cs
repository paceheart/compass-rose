using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PointerDownListener : MonoBehaviour, IPointerDownHandler {
    public UnityEvent callback;
    private Button button;

    void Start() {
        button = GetComponent<Button>();
    }
    
    public void OnPointerDown(PointerEventData eventData)
    {
        if(button.interactable) {
            callback.Invoke();
        }
    }
}
