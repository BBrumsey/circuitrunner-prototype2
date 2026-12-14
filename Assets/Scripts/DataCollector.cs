using UnityEngine;
using TMPro;

public class DataCollector : MonoBehaviour
{
    public TMP_Text dataText;
    public int dataCollected = 0;

    void Start()
    {
        UpdateDataText();
    }

    public void AddData()
    {
        dataCollected++;
        UpdateDataText();
    }

    void UpdateDataText()
    {
        if (dataText != null)
        {
            dataText.text = "Data: " + dataCollected;
        }
    }
}