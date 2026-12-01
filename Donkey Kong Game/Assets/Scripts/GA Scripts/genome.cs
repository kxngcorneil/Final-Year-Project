/*using UnityEngine; 

[System.Serializable]

//Our gene is a set of values that tells our player what to do in a slice
public struct Gene
{
    public int move;
    public int climb;
    public bool jump;
}

public class genome
{
    public Gene[] genes;
    public float fitness;

    public genome(int length, bool randomize)
    {
        genes = new Gene[length];

        if (randomize)
        {
            for (int i = 0; i < length; i++)
            {
                genes[i] = RandomGene();
                
            }
        }
    }

        public static Gene RandomGene()
    {
      Gene g = new Gene();
    g.move  = Random.Range(-1, 2);
    g.climb = Random.Range(-1, 2);
    g.jump  = Random.value < 0.1f;
    return g;
    }

    
 }
*/