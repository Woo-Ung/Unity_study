using UnityEngine;
using UnityEngine.UIElements;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject _enemyPrefabs;
    [SerializeField] private int _columns = 10;
    [SerializeField] private int _rows = 5;
    [SerializeField] private float _spacing = 2f;

    private void Start()
    {
        SpawnEnemies();
    }

    private void SpawnEnemies()
    {
        float startX = -(_columns - 1) * _spacing * 0.5f;

        for (int row = 0; row < _rows; row++)
        {
            for (int column = 0; column < _columns; column++)
            {
                Vector3 poition = new Vector3(startX + column * _spacing, 1f, row * _spacing);

                Instantiate(_enemyPrefabs, poition, Quaternion.identity, this.transform);
            }
        }
    }
}
