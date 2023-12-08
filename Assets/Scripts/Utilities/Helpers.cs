using System;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

public static class Helpers
{

    /// <summary>
    /// This is a function that converts normal rotation to Isometric rotation
    /// which is 45 on the y axis
    /// this function is static for all vector3's
    /// </summary>
    
    public static Vector3 ToIso(this Vector3 input) => isoMatrix.MultiplyPoint3x4(input);

    private static Matrix4x4 isoMatrix = Matrix4x4.Rotate(Quaternion.Euler(0, 45, 0));

    public static bool V3AlmostEqual(Vector3 a, Vector3 b, float comparisonNumber)
    {
        return Vector3.SqrMagnitude(a - b) < comparisonNumber;
    }

    public static string RemoveEmptyLines(string linesInput)
    {
        string[] lines = linesInput.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
        var nonEmptyLines = lines.Where(line => !string.IsNullOrWhiteSpace(line));
        string result = string.Join("\n", nonEmptyLines);
        return result;
        // return Regex.Replace(lines, @"^\s*$\n|\r", string.Empty, RegexOptions.Multiline).TrimEnd();
    }

    public static Vector3 GetRandomPointInsideCollider( this BoxCollider boxCollider )
    {
        Vector3 extents = boxCollider.size / 2f;
        Vector3 point = new Vector3(
            UnityEngine.Random.Range( -extents.x, extents.x ),
            UnityEngine.Random.Range( -extents.y, extents.y ),
            UnityEngine.Random.Range( -extents.z, extents.z )
        ) + boxCollider.center;
        return boxCollider.transform.TransformPoint( point );
    }
    public static List<PossibleExteriorPoint> FilterPositions(this List<PossibleExteriorPoint> positions, int distance)
    {
        List<PossibleExteriorPoint> filteredPositions = new();

        for (int i = 0; i < positions.Count; i++)
        {
            bool isValid = true;

            // Check against other positions
            for (int j = 0; j < filteredPositions.Count; j++)
            {
                if (Vector3.Distance(positions[i].Point, filteredPositions[j].Point) < distance)
                {
                    isValid = false;
                    break;
                }
            }

            if (isValid)
            {
                filteredPositions.Add(positions[i]);
            }
        }

        return filteredPositions;
    }

    public static Vector2 GetRandomPositionInRectTransform(this RectTransform parent, int multiplier)
    {
        float rectWidth = (parent.anchorMax.x - parent.anchorMin.x)*Screen.width;
        float rectHeight =(parent.anchorMax.y - parent.anchorMin.y)*Screen.height;
        Vector2 extents = new Vector2(rectWidth, rectHeight) / multiplier;
        Vector2 point = new(
            UnityEngine.Random.Range( -extents.x, extents.x ),
            UnityEngine.Random.Range( -extents.y, extents.y )
        );
        return point;
    }
}
