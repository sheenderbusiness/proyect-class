using UnityEngine;
using System.Collections;

public class BlinkScript : MonoBehaviour
{
    public float esperaMin = 3f;   
    public float esperaMax = 10f;  

    Light luz;

    void Start()
    {
        luz = GetComponentInChildren<Light>();
        StartCoroutine(Parpadear());
    }

    IEnumerator Parpadear()
    {
        while (true)
        {
            luz.enabled = true;
            yield return new WaitForSeconds(Random.Range(esperaMin, esperaMax));

            int veces = Random.Range(2, 6);
            for (int i = 0; i < veces; i++)
            {
                luz.enabled = false;
                yield return new WaitForSeconds(Random.Range(0.03f, 0.15f));
                luz.enabled = true;
                yield return new WaitForSeconds(Random.Range(0.03f, 0.2f));
            }
        }
    }
}