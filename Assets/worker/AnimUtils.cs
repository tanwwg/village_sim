using System;
using UnityEngine;
using Random = UnityEngine.Random;

public static class AnimUtils
{
    public static bool WalkTowards(this Transform transform, Vector3 target, float speed, float turnSpeed)
    {
        transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);
        
        var dir = target - transform.position;
        if (dir.sqrMagnitude > 0.01f)
        {
            var targetRot = Quaternion.LookRotation(dir);
            transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                targetRot,
                turnSpeed * Time.deltaTime
            );
        }
            
        var distance = Vector3.Distance(transform.position, target);
        return distance < 0.1f;
    }
    
    public static Vector3 RandomPointInBox(this BoxCollider box)
    {
        Vector3 localPoint = box.center + new Vector3(
            Random.Range(-box.size.x * 0.5f, box.size.x * 0.5f),
            Random.Range(-box.size.y * 0.5f, box.size.y * 0.5f),
            Random.Range(-box.size.z * 0.5f, box.size.z * 0.5f)
        );

        return box.transform.TransformPoint(localPoint);
    }
    
    public static Vector3 GenNewPosWithMinDistance(this Vector3 currentPos, Func<Vector3> generator, float minDistance, int maxTries = 9)
    {
        Vector3 newPos = currentPos;
        for(var i = 0; i < maxTries; i++)
        {
            newPos = generator();
            if (Vector3.Distance(currentPos, newPos) >= minDistance) break; 
        }
        return newPos;
    }

    public static Vector3 ZeroY(this Vector3 currentPos)
    {
        return new Vector3(currentPos.x, 0, currentPos.z);
    }
    
    public static T RandomItem<T>(this T[] array)
    {
        if (array == null || array.Length == 0)
            throw new System.InvalidOperationException("Cannot pick from a null or empty array");

        return array[Random.Range(0, array.Length)];
    }
        
}