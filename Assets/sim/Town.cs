
using UnityEngine;

public class GlobalConfig
{
    public float foodPerFarm = 3;
    public float eatPerTick = 2;
}

public static class MathExt
{
    public static int FloorInt(this float val)
    {
        return (int)Mathf.Floor(val);
    }
}

public class Town
{
    public int workers;
    public int farms;

    public int foodStock;
    
    

    public void Tick(GlobalConfig config)
    {
        var workFarms = System.Math.Min(farms, workers);
        
        var totalFood = (workFarms * config.foodPerFarm).FloorInt();
        totalFood -= (workers * config.eatPerTick).FloorInt();

        foodStock += totalFood;
    }
}