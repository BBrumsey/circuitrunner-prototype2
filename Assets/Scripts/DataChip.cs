using UnityEngine;

public class DataChip : MonoBehaviour
{
    private bool collected;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collected)
        {
            return;
        }

        DataCollector collector =
            collision.GetComponentInParent<DataCollector>();

        if (collector != null)
        {
            collected = true;
            collector.AddData();
            Destroy(gameObject);
        }
    }
}