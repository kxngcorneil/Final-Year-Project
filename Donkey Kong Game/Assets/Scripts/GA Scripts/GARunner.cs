using UnityEngine;

// Plays the role of BestTutorialEver.pde: creates the population and runs the main loop.
// Goes on an empty "GA" object.
public class GARunner : MonoBehaviour
{
    public GameObject dotPrefab;
    public Transform spawnPoint;

    public int populationSize = 100;
    public int brainSize = 300;
    [Range(0f, 1f)] public float mutationRate = 0.02f;
    public float timeScale = 1f;

       private void Start()
    {
        Time.timeScale = timeScale;
    }

   //will need to call pop methods here
    private void Update()
    {
     
      
    }
}