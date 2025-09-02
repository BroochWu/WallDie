using UnityEngine;

public class DungeonChooseManager : MonoBehaviour
{
    public int dungeonCount;//关卡总数
    public Transform panelContainer;
    public DungeonChoosePanel prefabPanel;

    void Start()
    {
        foreach (Transform child in panelContainer)
        {
            Destroy(child.gameObject);
        }

        for (int i = 1; i <= dungeonCount; i++)
        {
            var obj = Instantiate<DungeonChoosePanel>(prefabPanel, panelContainer);
            obj.Initialize(i);
        }
    }
}