using System.Collections.Generic;
using UnityEngine;
using System.Diagnostics;
public class WheelOfShadows : MonoBehaviour
{
    public List<int> nValues = new();
    public List<int> buildGoodList = new();
    private void Start()
    {
        CheckRotationStep();
        CheckVisualRotationStep();
    }

    void CheckRotationStep()
    {
        var stopwatch = new Stopwatch();
        stopwatch.Start();
        int itemsToRotate = nValues.Count;
        int maxMatches = 0;
        for(int i = 0; i < itemsToRotate; i++)
        {
            int matches = 0;

            if (nValues[i] > matches)
            {
                matches = nValues[i];
            }
            maxMatches = Mathf.Max(maxMatches, matches);
        }

        UnityEngine.Debug.Log($"Matches: {maxMatches}");
        stopwatch.Stop();
        UnityEngine.Debug.Log($"Time Taken: {stopwatch.Elapsed}");
    }

    void CheckVisualRotationStep()
    {
        var stopwatch = new Stopwatch();   
        stopwatch.Start();
        int itemsToRotate = nValues.Count;
        int maxMatches = 0;
        List<bool> isFindElement = new List<bool>();

        for (int element = 0; element < itemsToRotate; element++)
        {
            int matches = 0;
            for (int matchFound = 0; matchFound < nValues.Count; matchFound++)
            {
                int rotationSize = (element + matchFound) % itemsToRotate;

                if (nValues[matchFound] == rotationSize + 1)
                {
                    isFindElement.Add(true);
                    matches++;
                    UnityEngine.Debug.Log($"Match found! At {element} clock and {matchFound} turn.");
                }

                if (!buildGoodList.Contains(matchFound + 1) && matches == 0 && !isFindElement[matchFound])
                {
                    buildGoodList.Add(matchFound + 1);
                }

                maxMatches = Mathf.Max(maxMatches, matches);
            }
        }

        UnityEngine.Debug.Log($"Max Matches: {maxMatches} for each round.");
    }
}