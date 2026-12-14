using UnityEngine;

namespace MetroPulse
{
    public class BoardAttachment : MonoBehaviour
    {
        [SerializeField] Transform mount;
        [SerializeField] SkateboardDefinition equippedBoard;
        GameObject spawned;

        public void Equip(SkateboardDefinition definition)
        {
            equippedBoard = definition;
            if (spawned) Destroy(spawned);
            if (!mount || !equippedBoard || !equippedBoard.boardPrefab) return;
            spawned = Instantiate(equippedBoard.boardPrefab, mount);
            spawned.transform.localPosition = Vector3.zero;
            spawned.transform.localRotation = Quaternion.identity;
        }
    }
}
