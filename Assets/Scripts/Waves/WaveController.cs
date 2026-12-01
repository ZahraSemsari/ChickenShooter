using System.Collections;
using UnityEngine;

public sealed class WaveController : MonoBehaviour
{
    [SerializeField] private GameObject eggPrefab;
    [SerializeField] private GameObject giftPrefab;
    [SerializeField] private GameObject foodPrefab;
    public GameObject FoodPrefab => foodPrefab;
    public GameObject EggPrefab => eggPrefab;
    public GameObject GiftPrefab => giftPrefab;
    private int living;
    public int Living => living;
    public bool Spawning { get; private set; }
    public IEnumerator Execute(WaveDataSO wave, PoolService pool, Transform player)
    {
        living = 0;
        Spawning = true;
        float halfWidth = Camera.main.orthographicSize * Camera.main.aspect;
        int count = wave.Type == WaveType.Asteroid ? wave.AsteroidCount : wave.EnemyCount;
        for (int i = 0; i < count; i++)
        {
            var position = new Vector3(Random.Range(-halfWidth + 1, halfWidth - 1), 6, 0);
            int slotIndex = i;
            var item = pool.Rent(wave.Type == WaveType.Asteroid ? wave.AsteroidPrefab : wave.EnemyPrefab, position, go =>
            {
                if (wave.Type == WaveType.Asteroid) go.GetComponent<AsteroidController>().Initialize(pool, wave);
                else go.GetComponent<ChickenController>().Initialize(pool, wave,
                    FormationCalculator.Position(wave.Formation, slotIndex, count, wave.FormationSpacing, halfWidth), player, eggPrefab, giftPrefab, foodPrefab);
            });
            living++;
            item.Returned += Resolved;
            yield return new WaitForSeconds(wave.SpawnInterval);
        }
        Spawning = false;
        yield return new WaitUntil(() => living == 0);
        foreach (var egg in FindObjectsByType<EggProjectile>()) egg.GetComponent<PooledObject>().Return();
    }
    private void Resolved() { living--; }
}
