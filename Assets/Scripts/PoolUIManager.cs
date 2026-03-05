using UnityEngine;
using TMPro;

public class PoolUIManager : MonoBehaviour
{
    public ObjectPool poolManager;
    public TextMeshProUGUI displayText;

    void Update()
    {
        string info = "";

        foreach (var pool in poolManager.pools)
        {
            int active = 0;
            int inactive = 0;

            foreach (var obj in pool.objects)
            {
                if (obj.activeInHierarchy)
                    active++;
                else
                    inactive++;
            }

            info += pool.poolName +
                    "\nActive: " + active +
                    "\nInactive: " + inactive +
                    "\n\n";
        }

        displayText.text = info;
    }
}