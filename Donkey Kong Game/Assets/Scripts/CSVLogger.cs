using System.Globalization;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
public class CSVLogger 
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private string Header = 
    "run_id,algorithm,level,barrels,barrel_rate,time_scale,population,genome_length,mutation_rate," +
        "generation,succeeded,failed,completion_rate,best_fitness,avg_fitness,sum_fitness," +
        "best_progress,best_finish_time,real_seconds";

     private  string path;
    private  int runId;
    private  string algorithm;
    private  string level;
    private  string barrels;
    private  string barrelRate;
    private  int population;
    private  float genomeLength;
    private  float mutationRate;
    private  float startRealtime;

    public CSVLogger(string algorithm, int population, float genomeLength, float mutationRate, Spawner barrelSpawner)
    {
        this.algorithm = algorithm;
        this.population = population;
        this.genomeLength = genomeLength;
        this.mutationRate = mutationRate;

        level = SceneManager.GetActiveScene().name;

        if(barrelSpawner !=null && barrelSpawner.isActiveAndEnabled)
        {
            //get barrel info if possible
            barrels = "on";
            barrelRate = barrelSpawner.useRandomTime ? "random"  + barrelSpawner.minTime + "-" + barrelSpawner.maxTime
                : "fixed:" + barrelSpawner.minTime;
        }
        else
        {
            barrels = "off";
            barrelRate = "none";
        }
        startRealtime = Time.realtimeSinceStartup;

        //put in assests folder
        string folder = Path.Combine(Application.dataPath, "..", "Results");
        Directory.CreateDirectory(folder);
        path = Path.Combine(folder, "results.csv");

        //each time play button is pressed start a new "run" 
        runId = NextRunId();

        if(!File.Exists(path) || new FileInfo(path).Length == 0)
            Write(Header);


    }

    private int NextRunId()
    {
        if(!File.Exists(path)) return 1;

        try
        {
            //reading the rows backwards to skip issues
            string[] lines = File.ReadAllLines(path);
            for(int i = lines.Length - 1; i >=0; i--)
            {
                int last;
                if(int.TryParse(lines[i].Split(",")[0], out last)) return last  + 1;
            }
        }
        catch (System.IndexOutOfRangeException e)
        {
             Debug.LogWarning("Couldn't read results.csv to get the next run_id: ");
        }

        return 1;
    }

    public void Log(int generation, int succeeded, float bestFitness, float sumFitness,
                    float bestProgress, float bestFinishTime)
    {
    int failed = population - succeeded;
    float completionRate = population > 0 ? (float)succeeded/ population : 0f;
    float avgFitness = population > 0 ? sumFitness / population : 0f;
    float realSeconds = Time.realtimeSinceStartup - startRealtime;

        string row = string.Join(",",
            runId, algorithm, level, barrels, barrelRate,
            FormatFloat(Time.timeScale),
            population, FormatFloat(genomeLength), FormatFloat(mutationRate),
            generation, succeeded, failed, (completionRate),
            FormatFloat(bestFitness), FormatFloat(avgFitness), FormatFloat(sumFitness),
            FormatFloat(bestProgress), FormatFloat(bestFinishTime), FormatFloat(realSeconds));

        Write(row);
    }

    private void Write(string line)
    {
        try
        {
            File.AppendAllLines(path, new[] { line });
        }
        catch (IOException e)
        {
            Debug.LogWarning("CSV write failed (is the file open in Excel?): " + e.Message);
        }
    }

    private static string FormatFloat(float v)
    {
            if(float.IsNaN(v)) return "";
            return v.ToString("0.###", CultureInfo.InvariantCulture);
    }
}
    
    
