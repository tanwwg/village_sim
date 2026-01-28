using UnityEngine;

public enum WorkerState
{
    WalkToFarm, Farming, ReturnToHome, Rest
}

public enum WorkerFarmState
{
    Gather, Move
}

public class WorkerController : MonoBehaviour
{
    public WorkerState state = WorkerState.WalkToFarm;
    public WorkerFarmState farmState = WorkerFarmState.Move;
    
    public float walkSpeed = 1.0f;
    public float turnSpeed = 45.0f;
    public float minGatherDistance = 0.2f;
    public float gatherTime = 2.0f;
    public float farmTime = 120f;
    
    public Vector3 moveTo;
    public Farm farm;

    public Vector3 homePoint;
    
    public float nextTransition;
    public float startFarmTime;

    void Start()
    {
        moveTo = farm.transform.position;
    }

    void StartGathering()
    {
        this.state = WorkerState.Farming;
        this.farmState = WorkerFarmState.Gather;
        nextTransition = Time.time + 2.0f;
    }

    void MoveToNewGatherSpot()
    {
        this.state = WorkerState.Farming;
        this.farmState = WorkerFarmState.Move;
        this.nextTransition = Time.time + gatherTime;

        this.moveTo = this.transform.position.GenNewPosWithMinDistance(
            () => farm.box.RandomPointInBox().ZeroY(), minGatherDistance);
    }

    void Update()
    {
        var now = Time.time;
        
        if (this.state == WorkerState.WalkToFarm)
        {
            if (this.transform.WalkTowards(moveTo, walkSpeed, turnSpeed))
            {
                StartGathering();
                startFarmTime = now;
            }
        }
        else if (this.state == WorkerState.Farming)
        {
            if (this.farmState == WorkerFarmState.Gather && now > nextTransition)
            {
                MoveToNewGatherSpot();
            } 
            else if (this.farmState == WorkerFarmState.Move)
            {
                if (this.transform.WalkTowards(moveTo, walkSpeed, turnSpeed))
                {
                    StartGathering();
                }
            }
            farm.growPercent = (now - startFarmTime) / farmTime;
            if (farm.growPercent >= 1.0f) this.state = WorkerState.ReturnToHome;
        }
        else if (this.state == WorkerState.ReturnToHome)
        {
            if (this.transform.WalkTowards(homePoint, walkSpeed, turnSpeed))
            {
                this.state = WorkerState.WalkToFarm;
            }
        }
    }
}
