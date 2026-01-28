using Unity.Cinemachine;
using UnityEngine;

public class GameController : MonoBehaviour
{
    public Farm farmPrefab;

    public WorkerController workerPrefab;

    public Transform farmStartPoint;
    public Vector3 farmDelta;

    public CinemachineCamera cam;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for (var i = 0; i < 10; i++)
        {
            var farm = Instantiate(farmPrefab, farmStartPoint.position + farmDelta * i, Quaternion.identity);
            var worker = Instantiate(workerPrefab);
            
            worker.farm = farm;
        }

        InvokeRepeating(nameof(UpdateCam), 1.0f, 5.0f);
    }

    void UpdateCam()
    {
        var workers = FindObjectsByType<WorkerController>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
        cam.Follow = workers.RandomItem().transform;
    }

}
