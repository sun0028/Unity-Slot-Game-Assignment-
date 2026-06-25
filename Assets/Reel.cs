using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Reel : MonoBehaviour
{
    [Header("Assets")]
    public List<Sprite> symbolSprites; 
    public GameObject symbolPrefab;    
    
    [Header("Sizes")]
   
    public float symbolHeight = 220f; 
    
    private List<GameObject> spawnedSymbols = new List<GameObject>();
    public bool isSpinning = false;

    void Start()
    {

        for (int i = 0; i < 5; i++)
        {
            GameObject sym = Instantiate(symbolPrefab, transform);
            float startY = (i - 2) * symbolHeight;
            sym.transform.localPosition = new Vector3(0, startY, 0);
            
            sym.GetComponent<Image>().sprite = symbolSprites[Random.Range(0, symbolSprites.Count)];
            spawnedSymbols.Add(sym);
        }
    }

    public IEnumerator SpinReel(float duration, float speed)
    {
        isSpinning = true;
        float elapsed = 0;

        while (elapsed < duration)
        {
            foreach (GameObject sym in spawnedSymbols)
            {
                sym.transform.Translate(Vector3.down * speed * Time.deltaTime);

                if (sym.transform.localPosition.y < -symbolHeight * 2.5f)
                {
                    sym.transform.localPosition += new Vector3(0, symbolHeight * 5, 0);
              
                    sym.GetComponent<Image>().sprite = symbolSprites[Random.Range(0, symbolSprites.Count)];
                }
            }
            elapsed += Time.deltaTime;
            yield return null;
        }

        
        foreach (GameObject sym in spawnedSymbols)
        {
            float snappedY = Mathf.Round(sym.transform.localPosition.y / symbolHeight) * symbolHeight;
            sym.transform.localPosition = new Vector3(0, snappedY, 0);
        }

        isSpinning = false;
    }

   
    public string GetCentralSymbolName()
    {
        GameObject closest = spawnedSymbols[0];
        float minDistance = Mathf.Abs(closest.transform.localPosition.y);

        foreach (GameObject sym in spawnedSymbols)
        {
            float dist = Mathf.Abs(sym.transform.localPosition.y);
            if (dist < minDistance)
            {
                minDistance = dist;
                closest = sym;
            }
        }
        return closest.GetComponent<Image>().sprite.name;
    }
}