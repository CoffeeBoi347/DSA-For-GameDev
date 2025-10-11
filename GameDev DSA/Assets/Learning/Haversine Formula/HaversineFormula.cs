using UnityEngine;
public class HaversineFormula : MonoBehaviour
{
    public double latA;
    public double latB;
    public double longA;
    public double longB;

    private void Start()
    {
        CheckHaversineFormula(latA, latB, longA, longB);
    }

    void CheckHaversineFormula(double latA, double latB, double longA, double longB)
    {
        double R = 6371e3;

        double radLatA = latA * Mathf.Deg2Rad;
        double radLatB = latB * Mathf.Deg2Rad;

        double dLat = (latB - latA) * Mathf.Deg2Rad;
        double dLong = (longB - longA) * Mathf.Deg2Rad;

        double val = Mathf.Sin((float)(dLat/2)) * Mathf.Sin((float)(dLat/2)) + (Mathf.Cos((float)radLatA) * Mathf.Cos((float)radLatB) * Mathf.Sin((float)(dLong/2)) * Mathf.Sin((float)(dLong/2)));
        double inv = 2 * Mathf.Atan2(Mathf.Sqrt((float)val), Mathf.Sqrt((float)(1-val)));
        double d = R * inv;

        Debug.Log((float)d/1000);
    }
}