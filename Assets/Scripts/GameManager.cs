using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public int collectedParts = 0;
    public int requiredParts = 8;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    public void CollectPart()
    {
        collectedParts++;

        Debug.Log($"Детали: {collectedParts}/{requiredParts}");

        if (collectedParts >= requiredParts)
        {
            Debug.Log("Все детали собраны!");
        }
    }

    public bool HasAllParts()
    {
        return collectedParts >= requiredParts;
    }
}