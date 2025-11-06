using UnityEngine;

public class GridDisplay : MonoBehaviour
{
    void OnDrawGizmosSelected()
    {
        // This draws the grid in editor
        Gizmos.color = Color.white;

        float cellSize = 0.08f;
        float offset = 0.1f;

        for (int x = 0; x < 3; x++)
        {
            for (int z = 0; z < 3; z++)
            {
                float posX = -offset + (x * cellSize);
                float posZ = offset - (z * cellSize);

                Gizmos.DrawWireCube(
                    new Vector3(posX, 0.01f, posZ),
                    new Vector3(cellSize, 0.005f, cellSize)
                );
            }
        }
    }
}
