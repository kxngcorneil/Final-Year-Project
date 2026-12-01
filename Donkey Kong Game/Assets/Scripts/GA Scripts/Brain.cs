using UnityEngine;

[System.Serializable]
public struct Gene
{
    public int move;   
    public int climb;  
    public bool jump;
}

public class Brain
{
    public const float StepDuration = 0.2f;  
    public Gene[] genes;   
    public int step = 0;  

    public Brain(int size, bool randomize = true)
    {
        genes = new Gene[size];
        if (randomize) Randomize();
    }

 
    public void Randomize()
    {
        for (int i = 0; i < genes.Length; i++)
            genes[i] = RandomGene();
    }

  
    public static Gene RandomGene()
    {
        Gene g = new Gene();
        g.move  = Random.Range(-1, 2);
        g.climb = Random.Range(-1, 2);
        g.jump  = Random.value < 0.1f;
        return g;
    }


    public Brain Clone()
    {
        Brain clone = new Brain(genes.Length, false);
        //copy all gene from parent array
        System.Array.Copy(genes, clone.genes, genes.Length);
        //step starts at 0 for fresh run
        return clone;
    }

    // mutates the brain by setting some of the genes to random genes
    public void Mutate(float mutationRate)
    {
        for (int i = 0; i < genes.Length; i++)
        {
            if (Random.value < mutationRate)
                genes[i] = RandomGene();
        }
    }
}