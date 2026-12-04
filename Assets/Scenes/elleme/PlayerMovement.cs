using UnityEngine;

public class PlayerMovement : HeroMovement
{
    public float baseSpeed = 6f;
    public int oreCount = 0;

    public void SetOreCount(int count)
    {
        oreCount = count;
    }
}