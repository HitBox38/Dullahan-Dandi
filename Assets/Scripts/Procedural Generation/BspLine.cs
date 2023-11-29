using UnityEngine;

public class BspLine
{

    private Orientation orientation;
    private Vector2Int coordinates;

    public BspLine(Orientation _orientation, Vector2Int _coordinates)
    {
        orientation = _orientation;
        coordinates = _coordinates;
    }

    public Orientation Orientation { get => orientation; set => orientation = value;}
    public Vector2Int Coordinates { get => coordinates; set => coordinates = value;}

}

public enum Orientation
{
    Horizontal = 0,
    Vertical = 1
}