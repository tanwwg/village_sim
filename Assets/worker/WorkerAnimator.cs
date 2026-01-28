using System;
using UnityEngine;

public class WorkerAnimator: MonoBehaviour
{
    public WorkerController worker;
    public Animator animator;

    public WorkerFarmState lastFarmState;
    public Vector3 lastPos;

    private void Start()
    {
        lastPos = worker.transform.position;
    }

    public void LateUpdate()
    {
        var delta = worker.transform.position - lastPos;
        animator.SetFloat("speed", delta.magnitude / Time.deltaTime);

        animator.SetBool("isGather",
            worker.state == WorkerState.Farming && worker.farmState == WorkerFarmState.Gather);
        
        lastPos = worker.transform.position;
    }
}