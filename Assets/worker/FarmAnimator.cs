using UnityEngine;

public class FarmAnimator : MonoBehaviour
{
    public Farm farm;
    public Animator animator;

    public WorkerController allocated;

    void LateUpdate()
    {
        if (farm.growPercent > 0.0f)
        {
            animator.Play("farm_grow", 0, farm.growPercent);
        }
        else
        {
            animator.Play("farm_start", 0);
        }
    }
}
