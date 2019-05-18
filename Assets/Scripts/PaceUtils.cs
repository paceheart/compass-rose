using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using CreativeSpore.SuperTilemapEditor;

public static class PaceUtils {

    //
    // Extension Methods
    //
    
    public static Vector2Int SnapToNormalizedCardinal(this Vector2 vec2) {
        if(Mathf.Abs(vec2.x) > Mathf.Abs(vec2.y)) {
            return (vec2.x > 0) ? Vector2Int.right : Vector2Int.left;
        } else {
            return (vec2.y > 0) ? Vector2Int.up : Vector2Int.down;
        }
    }

    public static Vector2 Normal(this Collision2D collision) {
        Vector2 normal = Vector2.zero;
        foreach(ContactPoint2D hit in collision.contacts) {
            normal += hit.normal;
        }
        return normal / collision.contactCount;
    }
    
    public static Vector2 AverageContactPoint(this Collision2D collision) {
        Vector2 average = Vector2.zero;
        foreach(ContactPoint2D hit in collision.contacts) {
            // Debug.LogFormat("point = {0}", hit.point);
            average += hit.point;
        }
        // Debug.LogFormat("average = {0}, ", average / collision.contactCount);
        return average / collision.contactCount;
    }

    public static Vector2Int Negate(this Vector2Int v) {
        return new Vector2Int(-v.x, -v.y);
    }

    public static string SubstringFromEnd(string str, int charsToChopFromEnd){
        int len = str.Length;
        if(charsToChopFromEnd > len) { charsToChopFromEnd = len; }
        return str.Substring(0, len - charsToChopFromEnd);
    }

    // STETilemap utilities
    
    // Gets the grid X and Y position for a given tilemap and world position, and return a Vector2Int with the result.
    public static Vector2Int GetGridPositionFromWorldPosition(this STETilemap tilemap, Vector2 worldPosition) {
        Vector2 tileLocalPosition = tilemap.transform.InverseTransformPoint(worldPosition);
        return Vector2Int.RoundToInt(TilemapUtils.GetGridPosition(tilemap, tileLocalPosition));
        // Debug.LogFormat("CollisionSound dir {0:F4} point ({1:F4},{2:F4}) tilepos-world {3:F4} tilepos-local {4:F4} grid {5}",
        //                 dir, point.x, point.y, tilePosition, tileLocalPosition, gridLoc);
    }

    // physics utilities
    public static void AccelerateTo(this Rigidbody2D body, Vector2 targetVelocity, float maxAccel) {
        Vector2 deltaV = targetVelocity - body.velocity;
        Vector2 accel = deltaV/Time.fixedDeltaTime;

        if(accel.sqrMagnitude > maxAccel * maxAccel)
            accel = accel.normalized * maxAccel;

        body.AddForce(accel, ForceMode2D.Force);
    }

    //
    // Non-Extension Methods
    //
    
    public static void GUIAutoSizedTextBox(float xpivot, float ypivot, float xmargin, float ymargin, string str, GUIStyle textStyle, Color boxColor) {
        Vector2 boxSize = textStyle.CalcSize(new GUIContent(str));
        GUIBoxWithAlignment(xpivot, ypivot, boxSize.x, boxSize.y, xmargin, ymargin, str, textStyle, boxColor);
    }
    
    public static void GUIBoxWithAlignment(float xpivot, float ypivot, float width, float height, float xmargin, float ymargin, string str, GUIStyle style, Color boxColor) {
        Color previousColor = GUI.backgroundColor;
        GUI.backgroundColor = boxColor;
        GUI.Box(PaceUtils.NewRectWithAlignment(xpivot, ypivot, width, height, xmargin, ymargin, style.alignment), str, style);
        GUI.backgroundColor = previousColor;
    }

    // XPIVOT and YPIVOT are the "pin" point that you would give to a text box with alignment ALIGNMENT
    // So, the respective edge if alignment is up/down/left/right, and the center if alignment is middle/center.
    // uses GUI y (origin top left)
    // width and height do not include margins
    public static Rect NewRectWithAlignment(float xpivot, float ypivot, float width, float height, float xmargin, float ymargin, TextAnchor alignment) {
        Vector2 coords = ComputeRectWithAlignment(xpivot, ypivot, width, height, alignment);
        float x = coords.x;
        float y = coords.y;
        x -= xmargin;
        y -= ymargin;
        width += xmargin*2;
        height += ymargin*2;
        return new Rect(x, y, width, height);
    }

    private static Vector2 ComputeRectWithAlignment(float xpivot, float ypivot, float width, float height, TextAnchor alignment) {
        float x;
        float y;
        switch(alignment) {
            case TextAnchor.UpperLeft:
                x = xpivot;
                y = ypivot;
                break;
            case TextAnchor.UpperCenter:
                x = xpivot - width / 2;
                y = ypivot;
                break;
            case TextAnchor.UpperRight:
                x = xpivot - width;
                y = ypivot;
                break;
            case TextAnchor.MiddleLeft:
                x = xpivot;
                y = ypivot - height / 2;
                break;
            case TextAnchor.MiddleCenter:
                x = xpivot - width / 2;
                y = ypivot - height / 2;
                break;
            case TextAnchor.MiddleRight:
                x = xpivot - width;
                y = ypivot - height / 2;
                break;
            case TextAnchor.LowerLeft:
                x = xpivot;
                y = ypivot - height;
                break;
            case TextAnchor.LowerCenter:
                x = xpivot - width / 2;
                y = ypivot - height;
                break;
            case TextAnchor.LowerRight:
                x = xpivot - width;
                y = ypivot - height;
                break;
            default:
                Debug.LogError("Unexpected alignment " + alignment);
                x = 0;
                y = 0;
                break;
        }
        return new Vector2(x,y);
    }
        
}
