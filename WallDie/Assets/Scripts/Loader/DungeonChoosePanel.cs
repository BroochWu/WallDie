using UnityEngine;

public class DungeonChoosePanel : MonoBehaviour
{
    public int dungeonId;


    public void ChooseDungeon()
    {
        GameManager.instance.LoadScene("Dungeon");
        DungeonManager.instance.curDungeonId = dungeonId;
    }
}