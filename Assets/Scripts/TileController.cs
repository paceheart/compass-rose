using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using CreativeSpore.SuperTilemapEditor;

public enum Branch {
    Intro,
    Hub,
    Zillion,
    DogLeg,
    GreenGlassDoor,
    CompassRose
}

public class TileController : MonoBehaviour {

    // ID = tile type ID from tilemap
    // gridx, gridy = tile grid position of tile instance
    
    // General Constants
    public bool debugMode = false;
    public readonly Vector2Int[] cardinals = {Vector2Int.left, Vector2Int.up, Vector2Int.right, Vector2Int.down};
    public readonly int roomWidthInTiles = 20;
    public readonly int roomHeightInTiles = 11;
    public readonly int tilemapRowLength = 10;
    public readonly float tileSizeInUnits = 1.0f;
    public readonly int lastRelevantID = 139;
    public readonly int[] grayscaleAnimationIDs = {7, 8, 9, 17, 18, 19};
    public readonly int[] redscaleAnimationIDs = {7, 23, 24, 25, 26};
    public readonly int maxSeekTileDistance = 19;
    public readonly int upDoor = 65;
    public readonly int downDoor = 66;
    public readonly int leftDoor = 67;
    public readonly int rightDoor = 68;
    public readonly int specialTileID = 69;
    public readonly int originX = -5; // the left edge of the central hub room, room (0,0)
    public readonly int originY = -18; // the bottom edge of the central hub room, room (0,0)
    public CaptionedAudioClip roomTransitionSound;
    public CaptionedAudioClip gemTapSound;
    public TextAsset firstGemFirstTime;
    public TextAsset secondGemFirstTime;
    public TextAsset gemSecondTime;
    public TextAsset firstBranchText; // does not count the final branch
    public TextAsset secondBranchText; // does not count the final branch
    public TextAsset thirdBranchText; // does not count the final branch
    public TextAsset testersText;
    public TextAsset leftTestersText;
    public TextAsset rightTestersText;
    public TextAsset artText;
    public TextAsset leftArtText;
    public TextAsset rightArtText;
    public TextAsset soundText;
    public TextAsset leftSoundText;
    public TextAsset rightSoundText;
    public float dialogueBoxHowFarFromRoomTop = 3.1f; // in world units
    public float fallColorSwitchTime = 0.3f; // how fast the colors cycle while Rose is falling in the intro
    private float howLongToFall = 3.5f;
    private float howLongToFadeOut = 1f;
    private float howLongToStayBlackedOut = 2f;
    private float howLongToFadeIn = 8f;
    private float howLongToStartTalkingWhileFadingIn = 1.3f;
    public GameObject lateTitleCard;
    public GameObject lateLateTitleCard;
    public AudioClip lateTitleCardSound; // no caption
    public float lateTitleCardRequiredTime = 2f;
    public float lateLateTitleCardRequiredTime = 1f;
    public float lateLateTitleCardOptionalTime = 2f;

    // General Initialized Constants
    private Vector2Int theInvalidVector2Int;
    private TilemapGroup tilemapGroup;
    private STETilemap tilemap;
    private STETilemap floorTilemap;
    private STETilemap wallsTilemap;
    private STETilemap exitsTilemap;
    private Map map;
    public AudioSource audioSource;
    private UIController ui;
    private RoseController rose;
    private static Texture2D staticRectTexture;
    private static GUIStyle staticRectStyle;

    // General Variables
    [SerializeField]
    public GridData saveData;
    public Branch branch = Branch.Intro;
    public BranchData currentBranchData;
    public int currentRoomX = -3;
    public int currentRoomY = 2;
    public Vector2Int currentlyAnimatingDoor;
    public float doorCloseTime = -1;
    public float doorOpenTime = -1;
    public bool finishedIntroText = false;
    public bool dialogueParalyzed = false; // once you've read the dialogue in a room, you have to leave the room to reset it.

    // Intro Constants
    public TextAsset startScreenText;
    public TextAsset slipperyText;
    public TextAsset dontWannaGoText;
    public TextAsset discretionText;
    public TextAsset introText;
    public CaptionedAudioClip fallSound;
    public CaptionedAudioClip hitBottomSound;
    public SpriteRenderer caveEntranceGlow;
    public float glowTime = 0;
    public float glowSpeed = 0.6f;
    
    // Intro Variables
    public bool roseHasSaidHi = false;
    public bool outsideTheCave = true;
    public bool caveEntranceGlowing = false;
    public float fallTime = -1;
    public float fadeInTime = -1;
    public bool introMode = false;
    public bool safeToSneak = false; // set to true when the screen is obscured, so we can move Rose without the player seeing
    public int escapeAttempts = 0;
    private Vector2Int slipperyRoomPos = new Vector2Int(-1, 2);

    // Zillion Constants
    public TextAsset nothingFirstTime;
    public TextAsset nothingSecondTime;
    public CaptionedAudioClip teleportSound;
    public CaptionedAudioClip nothingSound;
    public readonly int firstZillionKeyID = 30;
    public readonly int lastZillionKeyID = 39;
    public readonly int[] zillionCloseButtons = {28, 29};
    public readonly int[] zillionDoorAnimationIDs = {5, 40, 42, 44, 46, 48, 3}; // from closed to open, top-left of each
    public readonly int[] zillionOpenDoorIDs = {3, 4, 13, 14};
    public readonly int zillionPuzzleCount = 7;

    public float howLongDoesZillionDoorTakeToOpen = 0.2f;
    public float howLongDoesZillionDoorTakeToClose = 0.1f;
    public float howLongDoesZillionKeyFlashTakeToFade = 0.3f;

    public CaptionedAudioClip doorOpen;
    public CaptionedAudioClip doorClose;
    public CaptionedAudioClip doorNope;
    public CaptionedAudioClip[] keyPushes;

    // Zillion Variables
    public Vector2Int currentlyFlashingButton;
    public float buttonFlashTime;

    // Dog Leg Constants
    public readonly int firstDogLegKeyID = 100;
    public readonly int lastDogLegKeyID = 109;
    public readonly int[] slimeDoorAnimationIDs = {130, 131, 132, 133, 134, 135, 136, 137, 138, 139}; // from closed to open
    public readonly int openSlimeDoor = 139;
    public readonly int firstDogLegGridX = 15; // the left edge of the first (0th) dog leg room
    public readonly int firstDogLegGridY = -8;  // the top edge of the first (0th) dog leg room
    public readonly int[,] dogLegCombinations = new int[,] { { 4,5,2,4 },
                                                             { 1,1,5,5 },
                                                             { 3,7,1,9 },
                                                             { 2,4,6,5 },
                                                             { 5,4,7,7 } };
    public readonly int[] dogLegGettingWarmCombination = new int[] { 4,3,4,3 }; // not the right combination, but getting warm...
    public readonly Vector2Int topGettingWarmPos = new Vector2Int(95, -9);
    public float howLongDoesSlimeDoorTakeToOpen = 0.4f;
    public float howLongDoesSlimeDoorTakeToClose = 0.2f;
    
    public CaptionedAudioClip slimeDoorOpen;
    public CaptionedAudioClip slimeDoorClose;
    public CaptionedAudioClip slimeDoorNope;
    public CaptionedAudioClip slimeKeyPush;

    // Green Glass Door Constants
    public readonly int firstGreenGlassGridY = -19; // the top edge of the first (0th) green glass door room
    public readonly int initialGreenGlassKeyID = 92;
    public readonly int firstGreenGlassKeyID = 112;
    public readonly int lastGreenGlassKeyID = 115;
    public readonly int[] greenGlassDoorMainAnimationIDs = {116, 117, 118, 119, 121, 122, 123, 124, 125};
    public readonly int[] greenGlassDoorEdgeAnimationIDs = {126, 127, 128, 129, 129, 129, 129, 129, 129};
    public readonly int openGreenGlassDoorMain = 125;
    public float howLongDoesGreenGlassDoorTakeToOpen = 0.6f;
    public float howLongDoesGreenGlassDoorTakeToClose = 0.3f;
    // 0 = pink, 1 = green, 2 = black, 3 = blue
    public readonly int[,] greenGlassKeyCombinations = new int[,] { {1,3,0,2},
                                                                    {2,1,2,0},
                                                                    {0,3,1,1},
                                                                    {3,0,1,1},
                                                                    {3,1,0,3},
                                                                    {2,2,0,1} };
    public CaptionedAudioClip greenGlassKeyPush; // swoosh
    public CaptionedAudioClip greenGlassDoorOpenSound; // stone grinding
    public CaptionedAudioClip greenGlassDoorCloseSound; // boom
    public CaptionedAudioClip greenGlassDoorNopeSound;
    public string greenGlassDoorDefaultHint1;
    public string greenGlassDoorSpecialHint1IfSolvedDogLeg;

    // Compass Rose Constants
    private Map.DIRECTIONS[] compassRoseCombination =
        new Map.DIRECTIONS[] { Map.DIRECTIONS.RIGHT, // Whichever = 9 = top oo    = green = east
                               Map.DIRECTIONS.DOWN,  // Until     = 5 = no oo     = blue  = south
                               Map.DIRECTIONS.DOWN,  // Conjoin   = 7 = no oo     = blue  = south
                               Map.DIRECTIONS.UP,    // Consider  = 8 = both oo   = black = north
                               Map.DIRECTIONS.DOWN,  // Once      = 4 = no oo     = blue  = south
                               Map.DIRECTIONS.LEFT   // Attain    = 6 = bottom oo = pink  = west
                                                       
    };
    public bool isWinning = false; // is your combination correct so far?
    public float teleportFadeOutTime = 0.2f;
    public float teleportStayWhiteTime = 0.3f;
    public float teleportFadeInTime = 0.4f;
    public float teleportTime = -1;
    public Map.DIRECTIONS teleportDirection;
    public int teleportMagnitude = 0;
    public string compassRoseComeBackLaterHint1;
    public string compassRoseIkuZeHint1;
    public Text endingTextBox;
    public Text leftEndingTextBox;
    public Text rightEndingTextBox;
    public Text bravelyRunAwayTextBox;
    public AudioClip endingMusic;
    public float endingMusicVolume = 1.0f;

    // Branch Data
    public BranchData introData;
    public BranchData hubData;
    public BranchData dogLegData;
    public BranchData greenGlassDoorData;
    public BranchData zillionData;
    public BranchData compassRoseData;
    
    // Use this for initialization that doesn't depend on other objects
    void Awake () {
        currentBranchData = introData;
        theInvalidVector2Int = new Vector2Int(-1, -1);
        tilemapGroup = GetComponent<TilemapGroup>();
        floorTilemap = GameObject.Find("Floor").GetComponent<STETilemap>();
        wallsTilemap = GameObject.Find("Walls").GetComponent<STETilemap>();
        exitsTilemap = GameObject.Find("Exits").GetComponent<STETilemap>();
        audioSource = GetComponent<AudioSource>();
        currentlyAnimatingDoor = theInvalidVector2Int;
        currentlyFlashingButton = theInvalidVector2Int;
        staticRectTexture = new Texture2D( 1, 1 );
        staticRectStyle = new GUIStyle();
        lateTitleCard.SetActive(false);
        lateLateTitleCard.SetActive(false);
        caveEntranceGlow.gameObject.SetActive(true);
     }
    
    // Use this for initialization that depends on other objects
    void Start () {
        ui = GameObject.Find("Compass Rose UI").GetComponent<UIController>();
        rose = GameObject.Find("Rose").GetComponent<RoseController>();
        map = ui.GetComponent<Map>();
        if(debugMode) {
            howLongToFall = 0.01f;
            howLongToFadeOut = 0.01f;
            howLongToStayBlackedOut = 0.01f;
            howLongToStartTalkingWhileFadingIn = 0.01f;
            howLongToFadeIn = 0.02f;
            lateTitleCardRequiredTime = 0f;
            lateLateTitleCardRequiredTime = 0f;
        }
        ui.CreateOrAdvanceDialogueBox(startScreenText.text);
    }

    void Update () {        
        if(IsFalling()) {
            fallTime += Time.deltaTime;   
        }
        if(teleportTime >= 0) {
            UpdateTeleport();
        }
        switch(branch) {
            case Branch.Intro :
                IntroUpdate();
                break;
            case Branch.Zillion :
                ZillionDoorUpdate();
                ZillionButtonUpdate();
                break;
            case Branch.DogLeg :
                SlimeDoorUpdate();
                break;
            case Branch.GreenGlassDoor :
                GreenGlassDoorUpdate();
                break;
        }}

    void OnGUI() {
        if(IsFalling()) {
            GUIFallSequence();
        } else if(teleportTime >= 0) {
            GUITeleportSequence();
        }
	}

    // the grid position of the bottom-left tile of the current room
    public Vector2Int CurrentRoomGridPosition() {
        int gridX = originX + roomWidthInTiles * currentRoomX;
        int gridY = originY + roomHeightInTiles * currentRoomY;
        return new Vector2Int(gridX, gridY);
    }
    
    // the world position of the bottom-left point of the bottom-left tile of the current room
    public Vector2 CurrentRoomWorldPosition() {
        // assumes tileSizeInUnits = 1
        return CurrentRoomGridPosition();
    }

    public Vector2 RoomWorldSize() {
        return new Vector2(roomWidthInTiles * tileSizeInUnits, roomHeightInTiles * tileSizeInUnits);
    }

    private CaptionedAudioClip RoomTransition(Map.DIRECTIONS dir) {
        ui.DialogueBoxDismiss();
        ui.dialogueBox.completed = false;
        dialogueParalyzed = false;
        if(branch == Branch.CompassRose) {
            return Teleport(dir);
        } else {
            Vector2Int prevGridLoc = new Vector2Int(currentRoomX, currentRoomY);
            ShiftRoomPosition(dir);
            if(!finishedIntroText) {
                NoteBranch(introData, prevGridLoc);
                outsideTheCave = false; // any room transition means you're no longer outside the cave
                caveEntranceGlowing = false; // and therefore, the cave entrance can stop glowing now
                caveEntranceGlow.gameObject.SetActive(false);
                if(currentRoomX == 0) {
                    StartCoroutine(FallDown());
                    return fallSound;
                }
            } else if(currentRoomX < 0) { NoteBranch(compassRoseData, prevGridLoc); }
            else if(currentRoomX > 0) { NoteBranch(dogLegData, prevGridLoc); }
            else if(currentRoomY < 0) { NoteBranch(greenGlassDoorData, prevGridLoc); }
            else if(currentRoomY > 0) { NoteBranch(zillionData, prevGridLoc);
                if(currentRoomY == zillionPuzzleCount + 1) {
                    ui.PlayLooped(nothingSound, audioSource);
                    //Debug.LogFormat("wind is whistling, loop = {0}", audioSource.loop);
                }
                if(currentRoomY == zillionPuzzleCount && dir == Map.DIRECTIONS.DOWN) {
                    audioSource.loop = false;
                    audioSource.Stop();
                    //Debug.LogFormat("wind stopped whistling, loop = {0}", audioSource.loop);
                }
            }
            else {
                NoteBranch(hubData, prevGridLoc);
            }
            return roomTransitionSound;
        }
    }
    
    // updates Rose position, camera position, currentRoomX/Y, and that's it.
    private void ShiftRoomPosition(Map.DIRECTIONS dir) {
        ShiftRoomPositionAtSpeed(dir, false, 1);
    }
    private void ShiftRoomPositionFast(Map.DIRECTIONS dir) {
        ShiftRoomPositionAtSpeed(dir, true, 1);
    }
    private void ShiftMultipleRoomPositionFast(Map.DIRECTIONS dir, int howManyRoomsToMove) {
        ShiftRoomPositionAtSpeed(dir, true, howManyRoomsToMove);
    }
    private void ShiftRoomPositionAtSpeed(Map.DIRECTIONS dir, bool fastCamera, int howManyRoomsToMove) {
        Vector3 roseTranslation = new Vector3(0,0,0);
        switch(dir) {
            case Map.DIRECTIONS.LEFT  : roseTranslation.x = -roomWidthInTiles;  currentRoomX -= howManyRoomsToMove; break;
            case Map.DIRECTIONS.RIGHT : roseTranslation.x =  roomWidthInTiles;  currentRoomX += howManyRoomsToMove; break;
            case Map.DIRECTIONS.UP    : roseTranslation.y =  roomHeightInTiles; currentRoomY += howManyRoomsToMove; break;
            case Map.DIRECTIONS.DOWN  : roseTranslation.y = -roomHeightInTiles; currentRoomY -= howManyRoomsToMove; break;
            default : Debug.LogErrorFormat("unexpected room transition {0} {1}", branch, dir);
                break;
        }
        roseTranslation *= howManyRoomsToMove;
        rose.transform.position += roseTranslation;
        if(fastCamera) {
            map.hitEdgeFast(dir);
        } else {
            map.hitEdge(dir);
        }
    }
    
    private void NoteBranch(BranchData bd, Vector2Int prevGridLoc) {
        bool justLeftTheHub = prevGridLoc.x == 0 && prevGridLoc.y == 0;
        if(justLeftTheHub && bd.branch == Branch.CompassRose) {
            isWinning = true; // you're at the beginning of the Compass Rose puzzle; set this to true since you haven't messed up yet
        }
        if(justLeftTheHub && !bd.seen && bd.branch != Branch.CompassRose) {
            RoseMumble(false, justLeftTheHub);
        } else {
            if(CurrentRoom() == slipperyRoomPos) {
                ui.CreateOrAdvanceDialogueBox(slipperyText.text);
            }
        }
        NoteBranch(bd);
    }
    private void NoteBranch(BranchData bd) {
        currentBranchData = bd;
        branch = bd.branch;
        if(CurrentRoom() == bd.trickiestRoomGridLoc) { bd.seenTrickiestRoom = true; }
        if(CurrentRoom() == bd.finalThingGridLoc) { bd.seenFinalThing = true; }
        
        // this must come after the text box so that the seen count is correct for the text box
        bd.seen = true;
        UpdateRoomTransitionBasedHints();
    }

    private bool IsKey(int id) {
        switch(branch) {
            case Branch.Zillion : return IsZillionKey(id);
            case Branch.DogLeg :  return IsDogLegKey(id);
            case Branch.GreenGlassDoor :  return IsGreenGlassKey(id);
            default:              return false;
        }}

    private int KeyCombination(int id, int keyx, int keyy) {
        switch(branch) {
            case Branch.Zillion : return id - firstZillionKeyID;
            case Branch.DogLeg : return DogLegKeyCombination(keyx, keyy);
            case Branch.GreenGlassDoor : return GreenGlassKeyCombination(keyx, keyy);
            default:
                Debug.LogErrorFormat("Could not get key combination for tile {0}", id);
                return -1;
        }}

    private bool IsDoorTopLeft(int id) {
        switch(branch) {
            case Branch.Zillion : return IsZillionDoorTopLeft(id);
                // This is incorrect for dogleg doors and green glass doors. It can't tell the difference between the top and bottom
                // of a dogleg door because we only have the id, not the flags. It happens to work because
                // we search outward from the key (or for green glass doors, fix x = 4) so we will happen to always encounter the top/left door tile first.
            case Branch.DogLeg :  return IsSlimeDoor(id);
            case Branch.GreenGlassDoor :  return IsGreenGlassDoor(id);
            default:              return false;
        }}

    private bool IsDoor(int id) {
        switch(branch) {
            case Branch.Zillion : return IsZillionDoor(id);
            case Branch.DogLeg :  return IsSlimeDoor(id);
            case Branch.GreenGlassDoor :  return IsGreenGlassDoor(id);
            default:              return false;
        }}

    private bool IsOpenDoor(int id) {
        // just checks the tile, not the saveData
        switch(branch) {
            case Branch.Zillion : return zillionOpenDoorIDs.Contains(id);
            case Branch.DogLeg :  return id == openSlimeDoor;
            case Branch.GreenGlassDoor :  return id == openGreenGlassDoorMain;
            default:              return false;
        }
    }

    private bool GetDoorState(int gridx, int gridy) {
        // true = open, false = closed
        return saveData.GetBoolState(gridx, gridy);
    }

    private bool IsClosedDoor(Vector2Int gridLoc) {
        return IsClosedDoor(gridLoc.x, gridLoc.y);
    }
    private bool IsClosedDoor(int gridx, int gridy) {
        int id = GetWallID(gridx, gridy);
        return IsDoor(id) && !IsOpenDoor(id);
    }
    
    int GetExitID(Vector2Int gridLoc) {
        return GetExitID(gridLoc.x, gridLoc.y);
    }
    int GetExitID(int gridx, int gridy) {
        return GetID(exitsTilemap, gridx, gridy);
    }
    int GetWallID(Vector2Int gridLoc) {
        return GetWallID(gridLoc.x, gridLoc.y);
    }
    int GetWallID(int gridx, int gridy) {
        return GetID(wallsTilemap, gridx, gridy);
    }

    int GetID(STETilemap tilemap, int gridx, int gridy) {
        /// -1 = not found
        Tile tile = tilemap.GetTile(gridx, gridy);
        for(int i = 0; i <= lastRelevantID; i++) {
            if(wallsTilemap.Tileset.GetTile(i) == tile) {
                return i;
            }
        }
        return -1;
    }

    public CaptionedAudioClip ActPosition(Vector2 mousePos) {
        if(introMode) {
            // can't click anything interesting during intro sequence, can only click to advance text
            ui.AdvanceExistingTextBox();
            return null;
        } else if(ui.IsATextBoxActive()) {
            // If a text box is active, it intercepts all clicks
            ui.AdvanceExistingTextBox();
            return null;
        } else {
            Vector2Int clickLoc = wallsTilemap.GetGridPositionFromWorldPosition(mousePos);
            if(IsInCurrentRoom(clickLoc) && !IsClosedDoor(clickLoc)) { // can't walk through closed doors
                int clickID = GetExitID(clickLoc);
                if(clickID == upDoor) {
                    return RoomTransition(Map.DIRECTIONS.UP);
                } else if(clickID == downDoor) {
                    return RoomTransition(Map.DIRECTIONS.DOWN);
                } else if(clickID == leftDoor) {
                    return RoomTransition(Map.DIRECTIONS.LEFT);
                } else if(clickID == rightDoor) {
                    return RoomTransition(Map.DIRECTIONS.RIGHT);
                } else if(clickID == specialTileID ) {
                    escapeAttempts++;
                    if(branch == Branch.Intro && (escapeAttempts >= 10 || debugMode)) {
                        return BravelyRunAway();
                    } else {
                        return RoseMumble(!ui.IsATextBoxActive(), false);
                    }
                }
            }
            return PushGrid(clickLoc, true);
        }
    }

    public CaptionedAudioClip ActDecrementPosition(Vector2 mousePos) {
        return IncrementOrDecrementPosition(mousePos, false);
    }

    public CaptionedAudioClip ActIncrementOrDecrementPosition(Vector2 mousePos, float mouseWheel) {
        bool isIncrement = (mouseWheel > 0) ? true : false;
        return IncrementOrDecrementPosition(mousePos, isIncrement);
    }

    private CaptionedAudioClip IncrementOrDecrementPosition(Vector2 mousePos, bool isIncrement) {
        if(branch == Branch.DogLeg || branch == Branch.GreenGlassDoor) { // scrolling Zillion numbers would be too much of a hint
            Vector2Int clickLoc = wallsTilemap.GetGridPositionFromWorldPosition(mousePos);
            return PushOrAntiPushGrid(clickLoc.x, clickLoc.y, isIncrement, false);
        }
        return null;
    }
    
    private Vector2Int CurrentRoom() {
        return new Vector2Int(currentRoomX, currentRoomY);
    }
    
    private CaptionedAudioClip RoseMumble(bool makeSound, bool justLeftTheHub) {
        if(!dialogueParalyzed) {
            string dboxString = LocationSpecificText(justLeftTheHub);
            if(dboxString != null && !ui.CreateOrAdvanceDialogueBox(dboxString)) {
                // dialogue box completed
                dialogueParalyzed = true;
                if(introMode) {
                    finishedIntroText = true;
                } 
            }
        }
        return makeSound ? GemSound() : null; // you can get the gem sound and also advance the dialogue box
    }

    private bool InTutorial() {
        // Is the player still in the tutorial cave, not yet having fallen down?
        return branch == Branch.Intro && !introMode;
    }
    
    public void NoteDialogueBoxCompleted() {
        if(!InTutorial()) {
            dialogueParalyzed = true;
        }
        if(introMode) {
            finishedIntroText = true;
        }
        if(CurrentRoom() == currentBranchData.finalThingGridLoc) { currentBranchData.examinedFinalThing = true; }
    }

    // where the text box should go in the current room
    public Vector2 TextBoxWorldPosition() {
        float dboxX = CurrentRoomWorldPosition().x + (roomWidthInTiles / 2); // centered wrt X
        float dboxY = CurrentRoomWorldPosition().y + roomHeightInTiles * tileSizeInUnits - dialogueBoxHowFarFromRoomTop;
        return new Vector2(dboxX, dboxY);
    }
    
    private CaptionedAudioClip GemSound() {
        switch(branch) {
            case Branch.DogLeg: return gemTapSound;
            case Branch.GreenGlassDoor: return gemTapSound;
            case Branch.Zillion: return null;
        }
        return null;
    }

    private string GemString() {
        return GemString(branch);
    }
    private string GemString(Branch br) {
        switch(br) {
            case Branch.DogLeg: return "emerald";
            case Branch.GreenGlassDoor: return "sapphire";
            default: return "whatever";
        }
    }
    
    private string OtherGemString() {
        switch(branch) {
            case Branch.DogLeg: return GemString(Branch.GreenGlassDoor);
            case Branch.GreenGlassDoor: return GemString(Branch.DogLeg);
            default: return "whatever else";
        }
    }
    
    private string LocationSpecificText(bool justLeftTheHub) {
        TextAsset textAsset = LocationSpecificTextAsset(justLeftTheHub);
        if(textAsset == null) {
            return null;
        } else {
            return textAsset.text.Replace("$OTHER_GEM", OtherGemString()).Replace("$GEM", GemString());
        }
    }

    private TextAsset LocationSpecificTextAsset(bool justLeftTheHub) {
        if(justLeftTheHub) {
            return EnterNewBranchTextAsset();
        } else {
            switch(branch) {
                case Branch.Intro:
                    if(escapeAttempts < 9) {
                        return dontWannaGoText;
                    } else if(escapeAttempts == 9) {
                        return discretionText;
                    } // escapeAttempts >= 10 is handled in RoomTransition
                    break;
                case Branch.Hub:
                    return finishedIntroText ? null : introText;
                case Branch.DogLeg:
                    if(ExaminedEmerald()) {
                        return gemSecondTime;
                    } else {
                        return ExaminedSapphire() ? secondGemFirstTime : firstGemFirstTime;
                    }
                case Branch.GreenGlassDoor: 
                    if(ExaminedSapphire()) {
                        return gemSecondTime;
                    } else {
                        return ExaminedEmerald() ? secondGemFirstTime : firstGemFirstTime;
                    }
                case Branch.Zillion: return zillionData.examinedFinalThing ? nothingSecondTime : nothingFirstTime;
            }
        }
        return null;
    }

    private bool ExaminedSapphire() {
        return greenGlassDoorData.examinedFinalThing;
    }
    
    private bool ExaminedEmerald() {
        return dogLegData.examinedFinalThing;
    }

    private TextAsset EnterNewBranchTextAsset() {
        if(branch == Branch.CompassRose) {
            return null;
        } else {
            int seenOtherBranches = SeenBranchCount();
            switch(seenOtherBranches) {
                case 0: return firstBranchText;
                case 1: return secondBranchText;
                case 2: return thirdBranchText;
                default:
                    Debug.LogErrorFormat("Unexpected branch seen count");
                    return null;
            }
        }
    }

    // only counts the 3 main branches
    private int SeenBranchCount() {
        int seenBranches = 0;
        if(zillionData.seen) { seenBranches++; }
        if(dogLegData.seen) { seenBranches++; }
        if(greenGlassDoorData.seen) { seenBranches++; }
        return seenBranches;
    }

    // only counts the 3 main branches
    private int SeenTrickiestCount() {
        int seenTrickiestBranches = 0;
        if(zillionData.seenTrickiestRoom) { seenTrickiestBranches++; }
        if(dogLegData.seenTrickiestRoom) { seenTrickiestBranches++; }
        if(greenGlassDoorData.seenTrickiestRoom) { seenTrickiestBranches++; }
        return seenTrickiestBranches;
    }

    // only counts the 3 main branches
    private int SolvedBranchCount() {
        int solvedBranches = 0;
        if(zillionData.seenFinalThing) { solvedBranches++; }
        if(dogLegData.seenFinalThing) { solvedBranches++; }
        if(greenGlassDoorData.seenFinalThing) { solvedBranches++; }
        // we do not count Compass Rose toward this
        return solvedBranches;
    }
    
    public bool SeenTrickiestRoomInThisBranch() {
        return introMode || debugMode || currentBranchData.seenTrickiestRoom;
    }

    public Hints BranchSpecificHints() {
        return currentBranchData.hints;
    }

    public bool UseAreYouSureHintConfirmation() {
        if(branch == Branch.Intro || currentBranchData.seenFinalThing) {
            return false;
        }
        // Don't ask "Are You Sure?" for non-immersive hints, like [This hint will unlock when...]
        Hints hints = currentBranchData.hints;
        if(hints.IsThereANextHint(hints.maxHintIndexRevealed)) {
            int nextHintIndex = hints.maxHintIndexRevealed+1;
            string nextHint = hints.PeekHint(nextHintIndex);
            if(nextHint != null && nextHint[0] == '[') {
                return false;
            }
        }
        return true;
    }
    
    public string HintsUsedSummary() {
        return HintsUsedInBranchSummary(hubData)
            + "\n" + HintsUsedInBranchSummary(zillionData)
            + "\n" + HintsUsedInBranchSummary(dogLegData)
            + "\n" + HintsUsedInBranchSummary(greenGlassDoorData)
            + "\n" + HintsUsedInBranchSummary(compassRoseData);
    }
    private string HintsUsedInBranchSummary(BranchData bd) {
        return HintHeaderForBranch(bd, bd.hints.maxHintIndexRevealed, "s Used:");
    }
    public string HintHeaderForCurrentBranch(int hintIndex) {
        return HintHeaderForBranch(currentBranchData, hintIndex, "");
    }
    private string HintHeaderForBranch(BranchData bd, int hintIndex, string postfix) {
        return System.String.Format("{0}{1} {2}/{3}", bd.name, postfix, hintIndex+1, bd.hints.TotalHintCount());
    }
    
    //
    // special-case hints
    //

    private void UpdateRoomTransitionBasedHints() {
        UpdateGeneralHint3();
        UpdateGreenGlassDoorHint1();
        UpdateCompassRoseHint1(); 
    }
    private void UpdateCombinationBasedHints() {
        UpdateDogLegGettingWarmHint();
    }
    
    // Update this whenever a key's value changes
    private void UpdateDogLegGettingWarmHint() {
        if(branch == Branch.DogLeg && CurrentRoom() == dogLegData.trickiestRoomGridLoc) {
            Vector2Int warmPos = topGettingWarmPos;
            if(DogLegMatchesGettingWarmHint(0) && DogLegMatchesGettingWarmHint(1) && DogLegMatchesGettingWarmHint(2) && DogLegMatchesGettingWarmHint(3)) {
                dogLegData.hints.ReplaceHint(3, "When I thought it was the number of words in each phrase, I feel like I might have been on the right track...|What else could I try that's similar?");
            }
        }
    }
    private bool DogLegMatchesGettingWarmHint(int i) {
        Vector2Int seekPos = new Vector2Int(topGettingWarmPos.x, topGettingWarmPos.y);
        seekPos.y = seekPos.y - 2*i;
        bool matches = saveData.GetState(seekPos, KeyDefault()) == dogLegGettingWarmCombination[i];
        // Debug.LogFormat("warm? seekPos {0} i {1} saveData {2} combo {3} result {4}", seekPos, i, saveData.GetState(seekPos, KeyDefault()), dogLegGettingWarmCombination[i], matches);
        return matches;
    }

    // Update this when SolvedBranchCount or SeenTrickiestCount changes
    private void UpdateGeneralHint3() {
        string newHint = GeneralHint3();
        if(newHint != null) {
            hubData.hints.ReplaceHint(3-1, newHint);
        }
    }
    private string GeneralHint3() {
        int solvedBranchCount = SolvedBranchCount();
        if(solvedBranchCount == 3 // special case: always update this hint if you've solved all three
           || ((solvedBranchCount == 1 || solvedBranchCount == 2)
               // don't update this hint until you've gotten to the tricky room of a puzzle you haven't solved
               && SeenTrickiestCount() > solvedBranchCount)) {
            string hint = "";
            if(zillionData.seenFinalThing)        { hint += "In the north puzzle, I could solve the first few rooms by just memorizing how many times I had to push each symbol,|but then the last room was like \"Gotcha! Now you can't just use trial and error, you need to look more closely.\"|"; }
            if(dogLegData.seenFinalThing)         { hint += "In the east puzzle, the first few rooms were like \"Count the number of legs of things\"|and the final room was like \"Gotcha! The real solution was something completely different all along.\"|"; }
            if(greenGlassDoorData.seenFinalThing) { hint += "In the south puzzle, the first few rooms were like \"What color is this?\"|but at the end it was like, \"Gotcha! The real solution was something completely different all along.\"|"; }
            if(solvedBranchCount < 3) {
                hint += "In this puzzle, I bet it's the same.|I bet the way I solved the first few rooms was just a wild goose chase,|and the real solution has been something different all along.";
            } else {
                if(compassRoseData.seen) {
                    hint += "In the final puzzle, though, I get the impression it's trying to help me instead of trick me.";
                } else {
                    hint += "I wonder if the west puzzle will be the same way...";
                }
            }
            return hint;
        }
        return null;
    }

    // Update this whenever you RoomTransition, so it can note when you enter the Dog Leg final gem room (seenFinalThing)
    private void UpdateGreenGlassDoorHint1() {
        if(!dogLegData.seenFinalThing) {
            greenGlassDoorData.hints.ReplaceHint(0, greenGlassDoorDefaultHint1);
        } else {
            greenGlassDoorData.hints.ReplaceHint(0, greenGlassDoorSpecialHint1IfSolvedDogLeg);
        }
    }

    // Update this whenever you RoomTransition, after SolvedBranchCount is updated via seenFinalThing
    private void UpdateCompassRoseHint1() {
        if(SolvedBranchCount() < 3) {
            compassRoseData.hints.ReplaceHint(0, compassRoseComeBackLaterHint1);
        } else {
            compassRoseData.hints.ReplaceHint(0, compassRoseIkuZeHint1);
        }
    }
    
    private bool IsInCurrentRoom(Vector2Int gridLoc) {
        return IsInRoom(gridLoc, currentRoomX, currentRoomY);
    }
    
    private bool IsInRoom(Vector2Int gridLoc, int roomX, int roomY) {
        int x = gridLoc.x - originX - roomX * roomWidthInTiles;
        int y = gridLoc.y - originY - roomY * roomHeightInTiles;
        //Debug.LogFormat("IsInRoom {0} ({1},{2}) ({3},{4})", gridLoc, roomX, roomY, x, y);
        return x >= 0 && x < roomWidthInTiles && y >= 0 && y < roomHeightInTiles;
    }

    private bool IsRelevantToCurrentDoor(Vector2Int gridLoc) {
        if(IsInCurrentRoom(gridLoc)) {
            return true;
        }
        // special case for the double-height green glass door room
        if(branch == Branch.GreenGlassDoor) {
            if(currentRoomY == -5) {
                return IsInRoom(gridLoc, currentRoomX, -6);
            }
            if(currentRoomY == -6) {
                return IsInRoom(gridLoc, currentRoomX, -5);
            }
        }
        return false;
    }
    
    public CaptionedAudioClip PushGrid(Vector2Int gridSlot, bool isClick) {
        return PushGrid(gridSlot.x, gridSlot.y, isClick);
    }
    public CaptionedAudioClip PushGrid(int gridx, int gridy, bool isClick) {
        return PushOrAntiPushGrid(gridx, gridy, true, isClick);
    }
    public CaptionedAudioClip PushOrAntiPushGrid(int gridx, int gridy, bool isIncrement, bool isClick) {
        int id = GetWallID(gridx, gridy);
        // Debug.LogFormat("PushGrid {0} {1} {2}", gridx, gridy, id);
        if(IsKey(id)) {
            Vector2Int doorPos = FindMyDoor(gridx, gridy);
            return PushKey(gridx, gridy, doorPos.x, doorPos.y, isIncrement);
        } else if(IsClosedDoor(gridx, gridy) && isClick) {
            return DoorNopeSound();
        } else if(IsZillionCloseButton(id)) {
            Vector2Int doorPos = FindMyDoor(gridx, gridy);
            return PushCloseButton(gridx, gridy, doorPos.x, doorPos.y);
        } else {
            return null;
        }}

    private CaptionedAudioClip PushCloseButton(int buttonx, int buttony, int doorx, int doory) {
        bool isOpen = GetDoorState(doorx, doory);
        AnimateButtonPush(buttonx, buttony);
        if(isOpen) {
            saveData.SetState(doorx, doory, 0); // 0 (false) = closed
            AnimateDoorClose(doorx, doory);
        }
        ResetKeys(buttonx, buttony);
        AnimateDoorStayClosed(doorx, doory);
        return doorClose;
    }

    private CaptionedAudioClip PushKey(int keyx, int keyy, int doorx, int doory, bool isIncrement) {
        int inputCount;
        if(isIncrement) {
            inputCount = saveData.IncState(keyx, keyy, KeyDefault(), KeyMax());
        } else {
            inputCount = saveData.DecState(keyx, keyy, KeyDefault(), KeyMax());
        }
        UpdateCombinationBasedHints();
        AnimateButtonPush(keyx, keyy);
        if(KeyAndNeighborsAllCorrect(keyx, keyy)) {
            saveData.SetState(doorx, doory, 1); // 1 (true) = open
            AnimateDoorOpen(doorx, doory);
            ui.PlayOneShot(KeyPushSound(inputCount), audioSource);
            return DoorOpenSound();
        } else { // wrong combination
            bool wasOpen = GetDoorState(doorx, doory);
            if(wasOpen) {
                saveData.SetState(doorx, doory, 0); // 0 (false) = closed
                AnimateDoorClose(doorx, doory);
                ui.PlayOneShot(KeyPushSound(inputCount), audioSource);
                return DoorCloseSound();
            } else { // was already closed
                return KeyPushSound(inputCount);
            }
        }}

    private int KeyDefault() {
        switch(branch) {
            case Branch.Zillion : return 0;
            case Branch.DogLeg  : return 0;
            case Branch.GreenGlassDoor : return -1;
            default :
                Debug.LogErrorFormat("No KeyDefault defined for {0}", branch);
                return -1;
        }}
    
    private int KeyMax() {
        switch(branch) {
            case Branch.Zillion : return 9;
            case Branch.DogLeg  : return 9;
            case Branch.GreenGlassDoor : return 3;
            case Branch.CompassRose : return 3;
            default :
                Debug.LogErrorFormat("No KeyMax defined for {0}", branch);
                return -1;
        }}
    
    CaptionedAudioClip DoorOpenSound () {
        switch(branch) {
            case Branch.Zillion : return doorOpen;
            case Branch.DogLeg  : return slimeDoorOpen;
            case Branch.GreenGlassDoor  : return greenGlassDoorOpenSound;
            default :
                Debug.LogErrorFormat("No DoorOpenSound defined for {0}", branch);
                return null;
        }}
    
    CaptionedAudioClip DoorCloseSound () {
        switch(branch) {
            case Branch.Zillion : return doorClose;
            case Branch.DogLeg  : return slimeDoorClose;
            case Branch.GreenGlassDoor  : return greenGlassDoorCloseSound;
            default :
                Debug.LogErrorFormat("No DoorCloseSound defined for {0}", branch);
                return null;
        }}
    
    CaptionedAudioClip DoorNopeSound () {
        switch(branch) {
            case Branch.Zillion : return doorNope;
            case Branch.DogLeg  : return slimeDoorNope;
            case Branch.GreenGlassDoor  : return greenGlassDoorNopeSound;
            default :
                Debug.LogErrorFormat("No DoorNopeSound defined for {0}", branch);
                return null;
        }}
    
    CaptionedAudioClip KeyPushSound (int inputCount) {
        switch(branch) {
            case Branch.Zillion : return keyPushes[inputCount];
            case Branch.DogLeg  : return slimeKeyPush;
            case Branch.GreenGlassDoor  : return greenGlassKeyPush;
            default :
                Debug.LogErrorFormat("No KeyPushSound defined for {0}", branch);
                return null;
        }}

    private int HasNeighborInt() {
        if(branch == Branch.GreenGlassDoor && (currentRoomY == -5 || currentRoomY == -6)) {
            return 1;
        } else {
            return 0;
        }        
    } 
    
    private bool KeyAndNeighborsAllCorrect(int keyx, int keyy) {
        if(debugMode) { return true; }
        for(int x = keyx - 1; x <= keyx + 1; x++) {
            for(int y = keyy - 1; y <= keyy + 1; y++) {
                for(int i = 1; i <= maxSeekTileDistance; i++) {
                    for(int neighbor = 0; neighbor <= HasNeighborInt(); neighbor++) {
                        foreach(Vector2Int cardinal in cardinals) {
                            Vector2Int seekPos = cardinal * i;
                            seekPos.x += x;
                            seekPos.y += y;
                            // special case for the double-height green glass door room
                            if(neighbor > 0 && branch == Branch.GreenGlassDoor) {
                                if(currentRoomY == -5) {
                                    seekPos.y -= roomHeightInTiles;
                                }
                                if(currentRoomY == -6) {
                                    seekPos.y += roomHeightInTiles;
                                }
                            }
                            if(IsRelevantToCurrentDoor(seekPos)) {
                                int keyID = GetWallID(seekPos);
                                if(IsKey(keyID)) {
                                    int inputCount = saveData.GetState(seekPos, KeyDefault());
                                    if(inputCount != KeyCombination(keyID, seekPos.x, seekPos.y)) {
                                        //Debug.LogFormat("unlock at ({0},{1}) failed because key at {2} was {3} instead of {4}", keyx, keyy, seekPos, inputCount, KeyCombination(keyID, seekPos.x, seekPos.y));
                                        return false;
                                    } else {
                                        //Debug.LogFormat("unlock at ({0},{1}) succeeding: key at {2} passed, {3} == {4}", keyx, keyy, seekPos, inputCount, KeyCombination(keyID, seekPos.x, seekPos.y));
                                    }}}}}}}}
        return true;
    }

    private Vector2Int FindMyDoor(int gridx, int gridy) {
        switch(branch){
            case Branch.Zillion : return FindMyZillionDoor(gridx, gridy);
            case Branch.DogLeg  : return FindMySlimeDoor(gridx, gridy);
            case Branch.GreenGlassDoor : return FindMyGreenGlassDoor(gridx, gridy);
            default:
                Debug.LogErrorFormat("Unexpected branch in FindMySlimeDoor ({0},{1})", gridx, gridy);
                return theInvalidVector2Int;
        }}

    private void ResetKeys(int buttonx, int buttony) {
        Vector2Int seekPos;
        for(int x = buttonx - 1; x <= buttonx + 1; x++) {
            for(int y = buttony - 1; y <= buttony + 1; y++) {
                for(int i = 1; i <= maxSeekTileDistance; i++) {
                    foreach(Vector2Int cardinal in cardinals) {
                        seekPos = cardinal * i;
                        seekPos.x += x;
                        seekPos.y += y;
                        if(IsZillionKey(GetWallID(seekPos.x, seekPos.y))) {
                            // Debug.LogFormat("close button at ({0},{1}) is resetting {2}", buttonx, buttony, seekPos);
                            saveData.SetState(seekPos, 0);
                        }}}}}}

    void DoorUpdate(float howLongDoesDoorTakeToOpen, float howLongDoesDoorTakeToClose, int[] doorAnimationIDs, int[] edgeAnimationIDs) {
        if(currentlyAnimatingDoor != theInvalidVector2Int) {
            if(doorOpenTime >= 0) {
                float opennessFraction = doorOpenTime / howLongDoesDoorTakeToOpen;
                int frameCount = doorAnimationIDs.Length;
                // if frameCount = 4, 0-0.25 -> 0, 0.25-0.5 -> 1, 0.5-0.75 -> 2, 0.75-1 -> 3
                int frame = Mathf.Clamp(Mathf.FloorToInt((opennessFraction * frameCount)), 0, doorAnimationIDs.Length-1);

                SetDoorTiles(currentlyAnimatingDoor.x, currentlyAnimatingDoor.y, doorAnimationIDs[frame], edgeAnimationIDs[frame]);

                if(doorOpenTime >= howLongDoesDoorTakeToOpen) {
                    currentlyAnimatingDoor = theInvalidVector2Int;
                    doorOpenTime = -1;
                }
            } else if(doorCloseTime >= 0) {
                float closednessFraction = doorCloseTime / howLongDoesDoorTakeToClose;
                int frameCount = doorAnimationIDs.Length;
                int frame = doorAnimationIDs.Length - 1 - Mathf.Clamp(Mathf.FloorToInt((closednessFraction * frameCount)), 0, doorAnimationIDs.Length-1);

                SetDoorTiles(currentlyAnimatingDoor.x, currentlyAnimatingDoor.y, doorAnimationIDs[frame], edgeAnimationIDs[frame]);

                if(doorCloseTime >= howLongDoesDoorTakeToClose) {
                    currentlyAnimatingDoor = theInvalidVector2Int;
                    doorCloseTime = -1;
                }
                
            }
        }
        if(doorOpenTime >= 0) {
            doorOpenTime += Time.deltaTime;
        }
        if(doorCloseTime >= 0) {
            doorCloseTime += Time.deltaTime;
        }}

    void AbortCurrentlyAnimatingDoor() {
        currentlyAnimatingDoor = theInvalidVector2Int;
        doorOpenTime = -1;
        doorCloseTime = -1;
    }
    
    void AnimateDoorOpen(int doorx, int doory) {
        AbortCurrentlyAnimatingDoor();
        currentlyAnimatingDoor = new Vector2Int(doorx, doory);
        doorOpenTime = 0;
    }
    
    void AnimateDoorClose(int doorx, int doory) {
        AbortCurrentlyAnimatingDoor();
        currentlyAnimatingDoor = new Vector2Int(doorx, doory);
        doorCloseTime = 0;
    }

    void AnimateDoorStayClosed(int doorx, int doory) {
        // doing anything would be misleading because it makes it look like the door is sort of almost capable of opening
    }

    void SetDoorTiles(int doorx, int doory, int mainTileID, int edgeTileID) {
        switch(branch){
            case Branch.Zillion : SetZillionDoorTiles(doorx, doory ,mainTileID); break;
            case Branch.DogLeg :  SetSlimeDoorTiles  (doorx, doory ,mainTileID); break;
            case Branch.GreenGlassDoor : SetGreenGlassDoorTiles  (doorx, doory ,mainTileID, edgeTileID); break;
            default: Debug.LogErrorFormat("Unexpected branch in SetDoorTiles {0}", branch); break;
        }
        wallsTilemap.UpdateMesh();
    }

    //////////
    // ZILLION
    //////////
    
    private bool IsZillionKey(int id) {
        return id >= firstZillionKeyID && id <= lastZillionKeyID;
    }

    private bool IsZillionCloseButton(int id) {
        return zillionCloseButtons.Contains(id);
    }
    
    private bool IsZillionDoorTopLeft(int id) {
        return zillionDoorAnimationIDs.Contains(id);
    }

    private bool IsZillionDoor(int id) {
        foreach(int animatingDoorID in zillionDoorAnimationIDs) {
            if(id == animatingDoorID
               || id == animatingDoorID + 1
               || id == animatingDoorID + tilemapRowLength
               || id == animatingDoorID + tilemapRowLength + 1)
                return true;
        }
        return false;
    }

    void ZillionButtonUpdate() {
        if(currentlyFlashingButton != theInvalidVector2Int) {
            if(buttonFlashTime >= 0) {
                int[] animationIDs;
                int id = GetWallID(currentlyFlashingButton);
                if(IsZillionCloseButton(id)) {
                    animationIDs = redscaleAnimationIDs;
                } else {
                    animationIDs = grayscaleAnimationIDs;
                }
                float darknessFraction = buttonFlashTime / howLongDoesZillionKeyFlashTakeToFade;
                int frameCount = animationIDs.Length;
                int frame = Mathf.Clamp(Mathf.FloorToInt((darknessFraction * frameCount)), 0, animationIDs.Length-1);

                SetButtonBackgroundTile(currentlyFlashingButton.x, currentlyFlashingButton.y, animationIDs[frame]);
                
                if(buttonFlashTime >= howLongDoesZillionKeyFlashTakeToFade) {
                    currentlyFlashingButton = theInvalidVector2Int;
                    buttonFlashTime = -1;
                }
            }
        }
        if(buttonFlashTime >= 0) {
            buttonFlashTime += Time.deltaTime;
        }}

    void AbortCurrentlyFlashingButton() {
        currentlyFlashingButton = theInvalidVector2Int;
        buttonFlashTime = -1;
    }
    
    void AnimateButtonPush(int buttonx, int buttony) {
        switch(branch){
            case Branch.Zillion :
                AbortCurrentlyFlashingButton();
                currentlyFlashingButton = new Vector2Int(buttonx, buttony);
                buttonFlashTime = 0;
                break;
            case Branch.DogLeg :
                int value = saveData.GetState(buttonx, buttony, KeyDefault());
                int tileID = firstDogLegKeyID + value;
                wallsTilemap.SetTile(buttonx, buttony, tileID);
                wallsTilemap.UpdateMesh();
                break;
            case Branch.GreenGlassDoor :
                int ggdValue = saveData.GetState(buttonx, buttony, KeyDefault());
                int ggdTileID = firstGreenGlassKeyID + ggdValue;
                wallsTilemap.SetTile(buttonx, buttony, ggdTileID);
                wallsTilemap.UpdateMesh();
                break;
            default:
                Debug.LogErrorFormat("Unexpected branch in SetDoorTiles {0}", branch);
                break;
        }
    }

    void SetZillionDoorTiles(int doorx, int doory, int mainTileID) {
        // Zillion door tiles are laid out in a 2x2 grid
        wallsTilemap.SetTile(doorx,   doory,   mainTileID);
        wallsTilemap.SetTile(doorx+1, doory,   mainTileID + 1);
        wallsTilemap.SetTile(doorx,   doory-1, mainTileID + tilemapRowLength);
        wallsTilemap.SetTile(doorx+1, doory-1, mainTileID + tilemapRowLength + 1);
    }
    
    void SetButtonBackgroundTile(int buttonx, int buttony, int tileid) {
        floorTilemap.SetTile(buttonx, buttony, tileid);
        floorTilemap.UpdateMesh();
    }
    
    private Vector2Int FindMyZillionDoor(int gridx, int gridy) {
        /// (-1, -1) = not found
        Vector2Int seekPos = new Vector2Int(gridx, gridy+1); // the top-left of a zillion door is one above its key
        for(int x = gridx + maxSeekTileDistance; x >= gridx - maxSeekTileDistance; x--) {
            seekPos.x = x;
            if(IsDoorTopLeft(GetWallID(seekPos.x, seekPos.y))) {
                // Debug.LogFormat("The zillion door for ({0},{1}) is at {2}", gridx, gridy, seekPos);
                return seekPos;
            }}
        Debug.LogErrorFormat("Could not find zillion door for tile at ({0} {1})", gridx, gridy);
        return theInvalidVector2Int;
    }

    void ZillionDoorUpdate() {
        DoorUpdate(howLongDoesZillionDoorTakeToOpen, howLongDoesZillionDoorTakeToClose, zillionDoorAnimationIDs, zillionDoorAnimationIDs);
    }
    
    //////////
    // DOG LEG
    //////////
    
    void SlimeDoorUpdate() {
        DoorUpdate(howLongDoesSlimeDoorTakeToOpen, howLongDoesSlimeDoorTakeToClose, slimeDoorAnimationIDs, slimeDoorAnimationIDs);
        // pulsate closed slime door
        if(currentlyAnimatingDoor == theInvalidVector2Int
           && Random.RandomRange(0, 10) == 0) {
            int gridX = firstDogLegGridX + (1 + CurrentDogLegRoomNumber()) * roomWidthInTiles - 1;
            int gridY = firstDogLegGridY - 8;
            if(IsClosedSlimeDoor(GetWallID(gridX, gridY))) {
                int slimeDoorIDOffset = Random.RandomRange(0, 2);
                int slimeDoorID = slimeDoorAnimationIDs[slimeDoorIDOffset];
                wallsTilemap.SetTile(gridX, gridY,   slimeDoorID, 0, eTileFlags.FlipV);
                wallsTilemap.SetTile(gridX, gridY-1, slimeDoorID, 0, eTileFlags.FlipV | eTileFlags.FlipH);
                wallsTilemap.UpdateMesh();
            }}}

    private int CurrentDogLegRoomNumber() {
        return currentRoomX - 1;
    }

    private bool IsDogLegKey(int id) {
        return id >= firstDogLegKeyID && id <= lastDogLegKeyID;
    }

    private bool IsSlimeDoor(int id) {
        return slimeDoorAnimationIDs.Contains(id);
    }

    private bool IsClosedSlimeDoor(int id) {
        return (id == slimeDoorAnimationIDs[0]) || (id == slimeDoorAnimationIDs[1]);
    }
    
    private Vector2Int FindMySlimeDoor(int gridx, int gridy) {
        /// (-1, -1) = not found
        int x = gridx + roomWidthInTiles - 1; // slime doors are on the far side of the room
        Vector2Int seekPos = new Vector2Int(x, gridy);
        for(int y = gridy-1; y >= gridy - maxSeekTileDistance; y--) {
            seekPos.y = y;
            if(IsDoorTopLeft(GetWallID(seekPos.x, seekPos.y))) {
                // Debug.LogFormat("The slime door for ({0},{1}) is at {2}", gridx, gridy, seekPos);
                return seekPos;
            }}
        Debug.LogErrorFormat("Could not find slime door for tile at ({0} {1})", gridx, gridy);
        return theInvalidVector2Int;
    }
    
    void SetSlimeDoorTiles(int doorx, int doory, int mainTileID) {
        // Dog leg door tiles are 2x1 with the bottom tile flipped upside down
        wallsTilemap.SetTile(doorx, doory,   mainTileID, 0, eTileFlags.FlipV);
        wallsTilemap.SetTile(doorx, doory-1, mainTileID, 0, eTileFlags.FlipV | eTileFlags.FlipH);
    }
    
    private int DogLegKeyCombination(int keyx, int keyy){
        int roomNum = DogLegRoomNumber(keyx);
        int keyNum = DogLegKeyNumber(keyy);
        if(keyNum < dogLegCombinations.GetLength(1)) {
            //Debug.LogFormat("DogLegKeyCombination {0} {1} {2} {3} {4} -> {5}", keyx, keyy, roomNum, keyNum, dogLegCombinations.GetLength(1), dogLegCombinations[roomNum, keyNum]);
            return dogLegCombinations[roomNum, keyNum];
        } else {
            Debug.LogErrorFormat("Invalid DogLegKeyCombination keyNum {0} for {1} {2}", keyNum, keyx, keyy);
        return -1;
        }}

    private int DogLegKeyNumber(int y) {
        // Given a y coordinate in a dog leg room, which key number is this? (starting at 0)
        // -8 -> 0, where -8 is firstDogLegGridY
        // -10 -> 1
        // -12 -> 2
        // -14 -> 3
        return (y - firstDogLegGridY) / -2; // double-check this if firstDogLegGridY ever becomes odd
    }
    
    private int DogLegRoomNumber(int x) {
        // Given an x coordinate in a dog leg room, which room number is this? (starting at 0)
        int currentRightX = firstDogLegGridX + roomWidthInTiles - 1;
        int currentLeftX =  firstDogLegGridX;
        for(int roomNum = 0; roomNum < dogLegCombinations.GetLength(0); roomNum++) {
            // 0: -25 .. -6
            // 1: -45 .. -26
            if(x >= currentLeftX && x <= currentRightX) {
                return roomNum;
            }
            currentLeftX  += roomWidthInTiles;
            currentRightX += roomWidthInTiles;
        }
        Debug.LogErrorFormat("Failed to find DogLegRoomNumber for {0}", x);
        return -1;
    }

    ////////////////////
    /// GREEN GLASS DOOR
    ////////////////////
    
    void GreenGlassDoorUpdate() {
        DoorUpdate(howLongDoesGreenGlassDoorTakeToOpen, howLongDoesGreenGlassDoorTakeToClose, greenGlassDoorMainAnimationIDs, greenGlassDoorEdgeAnimationIDs);
    }
    
    private bool IsGreenGlassKey(int id) {
        return id == initialGreenGlassKeyID || (id >= firstGreenGlassKeyID && id <= lastGreenGlassKeyID);
    }

    private int GreenGlassRoomNumber(int y) {
        // Given a y coordinate in a green glass door room, which room number is this? (starting at 0)
        int currentTopY =  firstGreenGlassGridY;
        int currentBottomY = firstGreenGlassGridY - roomHeightInTiles;
        for(int roomNum = 0; roomNum < greenGlassKeyCombinations.GetLength(0); roomNum++) {
            if(y >= currentBottomY && y <= currentTopY) {
                return roomNum;
            }
            currentTopY    -= roomHeightInTiles;
            currentBottomY -= roomHeightInTiles;
        }
        Debug.LogErrorFormat("Failed to find GreenGlassRoomNumber for {0}", y);
        return -1;
    }

    private int GreenGlassKeyCombination(int keyx, int keyy){
        int roomNum = GreenGlassRoomNumber(keyy);
        int keyNum = GreenGlassKeyNumber(keyx);
        if(keyNum < greenGlassKeyCombinations.GetLength(1)) {
            // Debug.LogFormat("GreenGlassKeyCombination {0} {1} {2} {3} {4} -> {5}", keyx, keyy, roomNum, keyNum, greenGlassKeyCombinations.GetLength(1), greenGlassKeyCombinations[roomNum, keyNum]);
            return greenGlassKeyCombinations[roomNum, keyNum];
        } else {
            Debug.LogErrorFormat("Invalid GreenGlassKeyCombination keyNum {0} for {1} {2} {3}", roomNum, keyNum, keyx, keyy);
        return -1;
        }}
    
    private int GreenGlassKeyNumber(int x) {
        // Given an x coordinate in a green glass door room, which key number is this? (starting at 0)
        // This accounts for some keys being a bit wonky due to clue length.
        if(x < 0) { return 0; }
        else if(x < 5) { return 1; }
        else if(x < 9) { return 2; }
        else return 3;
    }
    
    private bool IsGreenGlassDoor(int id) {
        // Does not count edges
        return greenGlassDoorMainAnimationIDs.Contains(id);
    }

    private bool IsClosedGreenGlassDoor(int id) {
        return id == greenGlassDoorMainAnimationIDs[0];
    }

    private Vector2Int FindMyGreenGlassDoor(int gridx, int gridy) {
        /// (-1, -1) = not found
        Vector2Int seekPos = new Vector2Int(8, gridy); // all green glass doors are at x = 8 and x = 9
        for(int y = gridy-1; y >= gridy - maxSeekTileDistance; y--) {
            seekPos.y = y;
            if(IsDoorTopLeft(GetWallID(seekPos.x, seekPos.y))) {
                // Debug.LogFormat("The green glass door for ({0},{1}) is at {2}", gridx, gridy, seekPos);
                return seekPos;
            }}
        Debug.LogErrorFormat("Could not find green glass door for tile at ({0} {1})", gridx, gridy);
        return theInvalidVector2Int;
    }
    
    void SetGreenGlassDoorTiles(int doorx, int doory, int mainTileID, int edgeTileID) {
        // Green glass door tiles are 2x2 with special edge tiles, mirrored across the Y-axis
        wallsTilemap.SetTile(doorx,   doory,   mainTileID, 0, eTileFlags.FlipH);
        wallsTilemap.SetTile(doorx+1, doory,   mainTileID, 0, eTileFlags.FlipH | eTileFlags.FlipV);
        wallsTilemap.SetTile(doorx,   doory+1, edgeTileID, 0, eTileFlags.FlipH);
        wallsTilemap.SetTile(doorx+1, doory+1, edgeTileID, 0, eTileFlags.FlipH | eTileFlags.FlipV);
    }

    ////////////////////////
    /// COMPASS ROSE
    ////////////////////////

    private CaptionedAudioClip Teleport(Map.DIRECTIONS dir) {
        currentRoomY = 0;
        int roomNum = -currentRoomX - 1; // currentRoomX tracks which of the 6 Compass Rooms we're in, regardless of which direction Rose exits

        // did you pick the correct direction? isWinning gets set to true when you enter this branch, and false if/when you mess up.
        Map.DIRECTIONS correctDir = compassRoseCombination[roomNum];
        if(dir != correctDir) {
            isWinning = false;
        }

        if(roomNum < compassRoseCombination.Length-1) {
            return BeginTeleport(Map.DIRECTIONS.LEFT, 1);
        } else { // exiting the final room
            if(isWinning) {
                return Win();
            } else {
                // combination incorrect, teleport back to the hub
                NoteBranch(hubData);
                return BeginTeleport(Map.DIRECTIONS.RIGHT, compassRoseCombination.Length);
            }
        }
    }

    private CaptionedAudioClip BeginTeleport(Map.DIRECTIONS dir, int howManyRoomsToTeleport) {
        teleportTime = 0; // activate GUITeleportSequence()
        // queue up the teleport action
        teleportDirection = dir;
        teleportMagnitude = howManyRoomsToTeleport;
        // keep your hands inside the cabin at all times while teleporting
        rose.paralysisTime = teleportFadeOutTime + teleportStayWhiteTime;
        return teleportSound;
    }

    private void UpdateTeleport() {
        teleportTime += Time.deltaTime;
        // if there is a teleport queued up and it's safe, do it
        if(teleportMagnitude > 0 && safeToSneak) {
            ShiftMultipleRoomPositionFast(teleportDirection, teleportMagnitude);
            teleportMagnitude = 0;
            if(currentRoomX == compassRoseData.trickiestRoomGridLoc.x) {
                compassRoseData.seenTrickiestRoom = true; // special case since Teleport doesn't go through RoomTransition
                    
            }
        }
    }

    // teleport effect complete; disable it
    private void DoneTeleporting() {
        teleportTime = -1;
    }

    private void GUITeleportSequence() {
        float timeFadingOut = teleportTime;
        bool      whitedOut = timeFadingOut > teleportFadeOutTime;
        float timeWhitedOut = timeFadingOut - teleportFadeOutTime;
        bool       fadingIn = timeWhitedOut > teleportStayWhiteTime;
        float  timeFadingIn = timeWhitedOut - teleportStayWhiteTime;
        safeToSneak = whitedOut && !fadingIn;
        if(fadingIn) {
            GUIFade(Color.white, Mathf.Lerp(1, 0, timeFadingIn / teleportFadeInTime));
            if(timeFadingIn > teleportFadeInTime) {
                DoneTeleporting();
            }
        } else if(whitedOut) {
            GUIFade(Color.white, 1);
        } else { // fadingOut
            GUIFade(Color.white, Mathf.Lerp(0, 1, timeFadingOut / teleportFadeOutTime));
        }
    }

    private CaptionedAudioClip Win() {
        ShiftRoomPosition(Map.DIRECTIONS.LEFT);
        endingTextBox.text = endingTextBox.text.Replace("$HINTS", HintsUsedSummary());
        endingTextBox.text = endingTextBox.text.Replace("$TESTERS_CENTER", testersText.text);
        leftEndingTextBox.text = leftEndingTextBox.text.Replace("$TESTERS_LEFT", leftTestersText.text);
        rightEndingTextBox.text = rightEndingTextBox.text.Replace("$TESTERS_RIGHT", rightTestersText.text);
        endingTextBox.text = endingTextBox.text.Replace("$ART_CREDITS_CENTER", artText.text);
        leftEndingTextBox.text = leftEndingTextBox.text.Replace("$ART_CREDITS_LEFT", leftArtText.text);
        rightEndingTextBox.text = rightEndingTextBox.text.Replace("$ART_CREDITS_RIGHT", rightArtText.text);
        endingTextBox.text = endingTextBox.text.Replace("$SOUND_CREDITS_CENTER", soundText.text);
        leftEndingTextBox.text = leftEndingTextBox.text.Replace("$SOUND_CREDITS_LEFT", leftSoundText.text);
        rightEndingTextBox.text = rightEndingTextBox.text.Replace("$SOUND_CREDITS_RIGHT", rightSoundText.text);
        ui.Win();
        ui.DelayThenPlayLooped(0.8f, endingMusic, endingMusicVolume, ui.endingMusicAudioSource); // no caption for music
        return roomTransitionSound;
    }

    private CaptionedAudioClip BravelyRunAway() {
        ShiftRoomPosition(Map.DIRECTIONS.LEFT);
        ui.BravelyRunAway();
        return roomTransitionSound;
    }

    ////////////////////////
    /// TUTORIAL (intro branch beginning)
    ////////////////////////

    private void IntroUpdate() {
        if(outsideTheCave && !ui.dialogueBox.isActiveAndEnabled){
            caveEntranceGlowing = true;
            roseHasSaidHi = true;
        }
        if(caveEntranceGlowing) {
            glowTime += Time.deltaTime;
            float radians = glowTime / glowSpeed;
            // negated so it starts at its lowest point
            float cosine = -Mathf.Cos(radians);
            float alpha = cosine/4; // max opacity = .25, negative alpha will presumably count as zero, which is good
            caveEntranceGlow.color = new Color(1, 1, 1, alpha);
        }
    }

    ////////////////////////
    /// INTRO (intro branch fall sequence)
    ////////////////////////
    
    public static void GUIDrawRect( Rect position, Color color )
    {
        staticRectTexture.SetPixel( 0, 0, color );
        staticRectTexture.Apply();
        staticRectStyle.normal.background = staticRectTexture;
        GUI.Box( position, GUIContent.none, staticRectStyle );
    }

    void GUISunset() {
        GUIStyle style = new GUIStyle();
        Color color = Color.green;
        ColorUtility.TryParseHtmlString("#956e9c", out color);
        int sliceCount = 20;
        float sliceHeight = Screen.height/sliceCount * 1.02f; // a little overlap to avoid gaps between slices
        for(int i = 0; i < sliceCount; i++) {
            float yTop = Mathf.Lerp(0, Screen.height, (float) i/sliceCount);
            color.r = (float) i/sliceCount;
            //Debug.LogFormat("{0} {1} {2}", yTop, sliceHeight, color);
            GUIDrawRect(new Rect(0, yTop, Screen.width, sliceHeight), color);
        }
    }

    public bool IsFalling() {
        return fallTime >= 0;
    }
    
    private IEnumerator FallDown() {
        // flashing rectangles
        fallTime = 0; // activate falling mode, see OnGUI
        rose.paralysisTime = howLongToFall + howLongToFadeOut + howLongToStayBlackedOut + howLongToStartTalkingWhileFadingIn; // disable input while falling, while blacked out, and while fading in
        yield return new WaitForSeconds(howLongToFall);

        // sneakily move toward the hub while the falling is blocking the view
        ShiftRoomPositionFast(Map.DIRECTIONS.DOWN);
                
        // hitBottomSound, fade to black
        ui.PlayOneShot(hitBottomSound, audioSource);
        // @todo add screenshake while fading
        // put falling rectangles under the dbox but in front of the tiles
        yield return new WaitForSeconds(howLongToFadeOut);

        // sneak into the hub while the fadeout is blocking the view
        ShiftRoomPositionFast(Map.DIRECTIONS.DOWN);
        branch = Branch.Hub;
        currentBranchData = hubData;
        
        // stay blacked out for a bit
        yield return new WaitForSeconds(howLongToStayBlackedOut);

        // start fading in for a bit before talking
        yield return new WaitForSeconds(howLongToStartTalkingWhileFadingIn);
        
        // intro dialogue, cave fades in to visible during dialogue
        introMode = true;  // activate intro mode (input paralysis ends now)
        RoseMumble(false, false);
        WaitForSeconds wait = new WaitForSeconds(0.1f);
        while(!finishedIntroText) {
            yield return wait; // wait for player to click through intro text
        }

        // when dbox dismissed:
        // - cave snaps to fully visible if it wasn't already
        // - late title card!
        lateTitleCard.SetActive(true);
        ui.PlayOneShot(lateTitleCardSound, audioSource);
        fallTime = -1; // remove all fall/fade effects
        yield return new WaitForSeconds(lateTitleCardRequiredTime);

        // late late title card!
        lateLateTitleCard.SetActive(true);
        ui.PlayOneShot(lateTitleCardSound, audioSource);
        yield return new WaitForSeconds(lateLateTitleCardRequiredTime);
        
        // now you can stop looking at the late title cards if you are in such a hurry
        introMode = false; // enables interacting with the world, including clicking on exits
        yield return new WaitForSeconds(lateLateTitleCardOptionalTime);
        lateTitleCard.SetActive(false);
        lateLateTitleCard.SetActive(false);
        yield break;
    }
    
    void GUIFallSequence() {
        float timeFadingOut = fallTime - howLongToFall;
        bool      blackedOut = timeFadingOut > howLongToFadeOut;
        float timeBlackedOut = timeFadingOut - howLongToFadeOut;
        bool      fadingIn = timeBlackedOut > howLongToStayBlackedOut;
        float timeFadingIn = timeBlackedOut - howLongToStayBlackedOut;

        if(fadingIn) {
            GUIFade(Color.black, Mathf.Lerp(1, 0, timeFadingIn / howLongToFadeIn));
        } else if(blackedOut) {
            GUIFade(Color.black, 1);
        } else {
            GUIFall();
        }
    }
    
    void GUIFall() {
        bool      fadingOut = fallTime > howLongToFall;
        float timeFadingOut = fallTime - howLongToFall;
        int offset = fadingOut ? 2 : (int)((fallTime % fallColorSwitchTime) / fallColorSwitchTime * 4);
        // Debug.LogFormat("offset {0} {1} {2} {3}", offset, fallTime, fallColorSwitchTime, (fallTime % fallColorSwitchTime) / fallColorSwitchTime * 4);
        Color fallColor = Color.blue;
        ColorUtility.TryParseHtmlString("#956e9c", out fallColor);
        int sliceCount = 20;
        float sliceHeight = Screen.height/sliceCount * 1.02f; // a little overlap to avoid gaps between slices
        for(int i = 0; i < sliceCount; i++) {
            float yTop = Mathf.Lerp(0, Screen.height, (float) i/sliceCount);
            Color color;
            int c = (i+offset) % 4;
            switch(c) {
                case 0: color = fallColor * 1.5f; break;
                case 1: color = fallColor; break;
                case 2: color = fallColor / 1.5f; break;
                case 3: color = fallColor / 3f; break;
                default: color = fallColor; break;
            }
            if(fadingOut) {
                float fadeOutAmount = Mathf.Lerp(1, 0, timeFadingOut / howLongToFadeOut);
                color *= fadeOutAmount;
            }
            color.a = 1;
            // Debug.LogFormat("{0} {1} {2} {3} {4} {5} {6}", fallTime, timeFadingOut, timeBlackedOut, timeFadingIn, yTop, sliceHeight, color);
            GUIDrawRect(new Rect(0, yTop, Screen.width, sliceHeight), color);
        }
	}

    // To fade out to COLOR, start alpha out at 0 and lerp it to 1.
    // To fade in from COLOR, start alpha out at 1 and lerp it to 0.
    void GUIFade(Color color, float alpha) {
        color.a = alpha;
        GUIDrawRect(new Rect(0, 0, Screen.width, Screen.height), color);
    }    
}

[System.Serializable]
public class GridData {
    public List<GridDatum> gridData; // This is inefficient but there aren't that many items so it's OK

    public int GetState(Vector2Int gridLoc, int initialValue) {
        return GetState(gridLoc.x, gridLoc.y, initialValue);
    }
    public int GetState(Vector2Int gridLoc) {
        return GetState(gridLoc.x, gridLoc.y);
    }
    public int GetState(int gridx, int gridy) {
        // default initialValue = 0
        return GetState(gridx, gridy, 0);
    }
    public int GetState(int gridx, int gridy, int initialValue) {
        foreach(GridDatum d in gridData) {
            if( gridx == d.gridx && gridy == d.gridy) {
                return d.state;
            }
        }
        return initialValue;
    }

    public bool GetBoolState(int gridx, int gridy) {
        return GetState(gridx, gridy) == 1;
    }

    public int DeleteState(int gridx, int gridy) {
        // default initialValue = 0;
        return DeleteState(gridx, gridy, 0);
    }
    public int DeleteState(int gridx, int gridy, int initialValue) {
        foreach(GridDatum d in gridData) {
            if( gridx == d.gridx && gridy == d.gridy) {
                gridData.Remove(d);
                return d.state;
            }
        }
        return initialValue;
    }
    
    public void SetState(Vector2Int gridLoc, int state) {
        SetState(gridLoc.x, gridLoc.y, state);
    }
    public void SetState(int gridx, int gridy, int state) {
        DeleteState(gridx, gridy);
        GridDatum d = new GridDatum(gridx, gridy, state);
        gridData.Add(d);
    }

    // public int IncState(int gridx, int gridy, int initialValue) {
    //     return IncStateGuts(gridx, gridy, initialValue, -1, false);
    // }
    public int IncState(int gridx, int gridy, int initialValue, int max) {
        /// @param max Roll over to zero if you increment above max
        return IncStateGuts(gridx, gridy, initialValue, max, true);
    }
    
    private int IncStateGuts(int gridx, int gridy, int initialValue, int max, bool maxProvided) {
        int result = DeleteState(gridx, gridy, initialValue);
        result++;
        if (maxProvided && result > max) {
            result = 0;
        }
        GridDatum d = new GridDatum(gridx, gridy, result);
        gridData.Add(d);
        return result;
    }
    
    public int DecState(int gridx, int gridy, int initialValue, int max) {
        /// @param max Roll over to the max if you increment below zero
        return DecStateGuts(gridx, gridy, initialValue, max, true);
    }
    
    private int DecStateGuts(int gridx, int gridy, int initialValue, int max, bool maxProvided) {
        int result = DeleteState(gridx, gridy, initialValue);
        result--;
        if (maxProvided && result < 0) {
            result = max;
        }
        GridDatum d = new GridDatum(gridx, gridy, result);
        gridData.Add(d);
        return result;
    }
}

[System.Serializable]
public class GridDatum {
    public int gridx;
    public int gridy;
    public int state;

    public GridDatum(int new_gridx, int new_gridy, int new_state) {
        gridx = new_gridx;
        gridy = new_gridy;
        state = new_state;
    }
}

[System.Serializable]
public class BranchData {
    public Branch branch;
    public string name;
    public bool seen;
    public bool seenTrickiestRoom;
    public bool seenFinalThing;
//    public bool leftFinalThing;
    public bool examinedFinalThing;
    public Vector2Int trickiestRoomGridLoc;
    public Vector2Int finalThingGridLoc;
    public Hints hints;
}
