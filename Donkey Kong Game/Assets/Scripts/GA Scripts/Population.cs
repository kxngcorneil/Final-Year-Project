using System.Collections.Generic;
using UnityEngine;

public class Population : MonoBehaviour
{
    public Dot dotPrefab;
    public Transform spawnPoint;
    public int size = 100;
    public int brainSize = 500;
    public float mutationRate = 0.01f;

    [Header("Info")]
    public int gen = 1;
    public float bestFitness;
    public float fitnessSum;

    private Dot[] dots;

    [Header("Speed")]
[Range(0.1f, 109f)]
public float timeScale = 1f;

    void Start()
    {
        Brain[] brains = new Brain[size];
        for (int i = 0; i < size; i++)
        {
            brains[i] = new Brain(brainSize);

         
        }
           SpawnDots(brains);

    }
    void Update()
    {
         Time.timeScale = timeScale;
        if (AllDotsFinished())
        {
            NaturalSelection();
        }

    }

    private void SpawnDots(Brain[] brains)
    {
        if (dots != null)
        {
            foreach (Dot d in dots)
            {
                if (d != null)
                {
                    Destroy(d.gameObject);
                }
            }
        }

        dots = new Dot[size];
        for (int i = 0; i < size; i++)
        {
            dots[i] = Instantiate(dotPrefab, spawnPoint.position, Quaternion.identity);

            dots[i].Init(brains[i], i==0 && gen > 1);
        }
    }

    private bool AllDotsFinished()
    {
        foreach(Dot d in dots)
        if(!d.finished) return false;
        return true;
    }

    private void CalculateFitnessSum()
    {
        fitnessSum = 0;
        foreach(Dot d in dots)
        {
            d.CalculateFitness();
            fitnessSum += d.fitness;
        }
    }

    private Dot GetBestDot()
    {
        Dot best = dots[0];
        foreach(Dot d in dots)
        if(d.fitness > best.fitness) best = d; 
        return best;
    }

    private Dot SelectParent()
    {
        float rand = Random.Range(0f, fitnessSum);
        float running = 0;

        foreach(Dot d in dots)
        {
            running += d.fitness;
            if(running > rand) return d;
        }
        return dots[0];
    }

    private void NaturalSelection()
    {
        CalculateFitnessSum();
        Dot best = GetBestDot();
        bestFitness = best.fitness;

        int finishers = 0; 
        foreach(Dot d in dots)
            if (d.reachedGoal)
            {
                finishers++;
                
            }
             Debug.Log("Gen " + gen + " | best fitness " + bestFitness + " | reached goal " + finishers + "/" + size);
             Brain[] next = new Brain[size];

             next[0] = best.GimmeBaby();
             for(int i = 1; i < size; i++)
        {
            next[i] = SelectParent().GimmeBaby();
        }

        for(int i = 1; i < size; i++)
        {
            next[i].Mutate(mutationRate);

            
        }

        gen++;
        SpawnDots(next);



    }

}

