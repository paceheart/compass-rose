using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using CreativeSpore.SuperTilemapEditor;

public class RoseController : MonoBehaviour {

    // Constants
    private AudioSource audioSource;
    public enum RoseState {
        Idle,
        Walking, // walking freely
        PushingParalyzed, // pushing with one hand, uninterruptible bit
        PushingIdle, // exactly like Idle except with one hand up
        Paralyzed, // incapable of intentional movement
    }

    // Constant Variables
    public float maxWalkSpeed = 120;
    public float walkAccel = 212;
    public float pushParalysisTime = 0.1f;
    public float scrollParalysisTime = 0.03f;
    public float pushKnockbackSpeed = 10;
    public float mouseWheelIncrement = 0.09f; // how much mouse wheel movement does it take to scroll a number by 1?
    private TileController tileController;
    private UIController ui;

    // Variable variables
    public RoseState state = RoseState.Idle;
    
    public Vector2 inputMouse;
    public float inputWheel = 0;
    public bool inputAction = false;
    public bool doAction = false;

    public Vector2 previousVelocity; // Rose's velocity on the previous physics frame
    public Vector2Int facing; // what direction Rose is currently facing
    public bool isActionParalyzed = false;
    public float paralysisTime = 0; // countdown for how many seconds Rose cannot move of her own volition


    // Use this for initialization that only depends on this object and no other objects
    private void Awake()
    {
        facing = Vector2Int.down;
        isActionParalyzed = false;
        audioSource = GetComponent<AudioSource>();
    }
    
    // Use this for initialization that depends on other objects
	void Start () {
        ui = GameObject.Find("Compass Rose UI").GetComponent<UIController>();
        tileController = GameObject.Find("PaceTilemapGroup").GetComponent<TileController>();
 	}
	
    //
	// Update is called once per frame, after FixedUpdate. It's for game logic.
    //
	public void Update () {
        switch(state) {
            case RoseState.Paralyzed:
                if(!ui.youWon) { // if you win, you can't move EVER AGAIN
                    paralysisTime -= Time.deltaTime;
                }
                if(paralysisTime <= 0) PossiblyChangeState(RoseState.Idle);
                break;
                
            case RoseState.PushingParalyzed:
                if(!ui.youWon) { // if you win, you can't move EVER AGAIN
                    paralysisTime -= Time.deltaTime;
                }
                if(paralysisTime <= 0) PossiblyChangeState(RoseState.PushingIdle);
                break;
                
            case RoseState.PushingIdle:
            case RoseState.Idle:
            case RoseState.Walking:
                break;
                
            default:
                Debug.Log("fallthrough state " + state);
                break;
        }
	}

    public bool PossiblyHandleRoseInput() {
        if(state == RoseState.Idle || state == RoseState.PushingIdle || state == RoseState.Walking) {
            HandleRoseInput();
            return true;
        } else {
            return false;
        }
    }

    private void HandleRoseInput() {
        GetInput();
        if(Input.GetMouseButtonDown(0)) {
            MouseLeftClickAct();
        } else if (Input.GetMouseButtonDown(1)) {
            MouseRightClickAct();
        } else if(Mathf.Abs(inputWheel) > mouseWheelIncrement) {
            MouseWheelAct();
        }
        if(doAction) {
            doAction = false;
        } else {
            PossiblyQueueUpAction(inputAction); // must not be called after doAction = false so that doAction can't be instantly reset to true
        }
    }

    void MouseLeftClickAct() {
        CompleteAction(tileController.ActPosition(inputMouse), pushParalysisTime);
    }
    
    void MouseRightClickAct() {
        CompleteAction(tileController.ActDecrementPosition(inputMouse), pushParalysisTime);
    }
    
    void MouseWheelAct() {
        CompleteAction(tileController.ActIncrementOrDecrementPosition(inputMouse, inputWheel), scrollParalysisTime);
        inputWheel = 0;
    }
    
    void CompleteAction(CaptionedAudioClip pushSound, float paralysisTime) {
        if(pushSound != null) {
            ui.PlayOneShot(pushSound, audioSource);
        }
        PossiblyChangeState(RoseState.PushingParalyzed);
        this.paralysisTime += paralysisTime;
    }

    bool PossiblyQueueUpAction(bool inputAction) {
        if(inputAction && !isActionParalyzed) {
            switch(state) {
                case RoseState.Paralyzed:
                case RoseState.PushingParalyzed:
                    doAction = false;
                    break;
                case RoseState.PushingIdle:
                case RoseState.Idle:
                case RoseState.Walking:
                    doAction = true;
                    isActionParalyzed = true;
                    break;
                default:
                    Debug.Log("fallthrough action state " + state);
                    break;
            }
        }
        return doAction;
    }
    
    void GetInput() {
        // move input
        inputMouse = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        inputWheel += Input.GetAxis("Mouse ScrollWheel");
        inputAction = false;
        isActionParalyzed = false;
    }

    //
    // Directional Paralysis, to prevent bumpbumpbump
    //

    void PossiblyChangeState(RoseState newState) {
        if(state == newState) {
            // don't change if no-op
            return;
            // } else if(state == RoseState.PushingIdle && newState == RoseState.PushingParalyzed) {
            //     // PushingIdle -> PushingParalyzed = PushingIdle -> PushingIdle
            //     // If you were already pushing, you can stop any time you wish now
            //     return;
        } else {
            ChangeState(newState);
        }
    }

    void ChangeState(RoseState newState) {
        state = newState;
    }
    
}
