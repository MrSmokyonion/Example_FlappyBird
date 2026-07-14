using System;
using System.Collections;
using UnityEngine;
using Random = System.Random;

public class PipeSpawner : MonoBehaviour
{
    public GameObject pipePrefab;   // 파이프 프리팹
    public float spawnRate; //파이프를 소환하는 딜레이, 쿨타임 등등..
    public float heightRange;   //파이프가 소환될 때 높낮이 범위

    private void Start()
    {
        StartCoroutine(SpawnPipeRepeat());
    }

    private IEnumerator SpawnPipeRepeat()
    {
        while (true)
        {
            float randomPositionY = UnityEngine.Random.Range(-heightRange, heightRange);
            Vector3 spawnPosition = new Vector3(transform.position.x, randomPositionY, transform.position.z);
            Instantiate(pipePrefab, spawnPosition, Quaternion.identity);
            
            yield return new WaitForSeconds(spawnRate);
        }
    }
}
