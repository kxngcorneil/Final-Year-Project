using UnityEngine; 

[System.Serializable]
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
                genes[i].move = Random.Range(-1, 2);
                genes[i].climb = Random.Range(-1, 2);
                genes[i].jump = Random.value < 0.1f;
            }
        }

    
    }
}