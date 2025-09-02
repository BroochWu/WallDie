using UnityEngine;
using UnityEngine.UI;

public class DungeonChoosePanel : MonoBehaviour
{
    private int dungeonId;
    public Text textDungeonName;

    public void Initialize(int dungeonId)
    {
        this.dungeonId = dungeonId;
        textDungeonName.text = $"第 {dungeonId} 关";
    }

    public void ChooseDungeon()
    {
        GameManager.instance.LoadScene("Dungeon");
        DungeonManager.instance.curDungeonId = dungeonId;
    }
}