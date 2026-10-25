using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject prefab;
    public bool useRandomTime = true;
    public float minTime = 2f;
    public float maxTime = 4f;

    private void OnEnable()
    {
        Invoke(nameof(Spawn), GetDelay());
    }

    private void OnDisable()
    {
        CancelInvoke();
    }

    private void Spawn()
    {
        Instantiate(prefab, transform.position, Quaternion.identity);
        Invoke(nameof(Spawn), GetDelay());
    }

    private float GetDelay()
    {
        if (!useRandomTime) return minTime;
        return Random.Range(Mathf.Min(minTime, maxTime), Mathf.Max(minTime, maxTime));
    }

}
