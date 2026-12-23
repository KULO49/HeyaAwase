
using UnityEngine;
using System;

public class RoomGenerator : MonoBehaviour
{
    [Serializable]
    public class RoomSpawnArea
    {
        [Header("生成範囲")]
        public Transform spawnMin;
        public Transform spawnMax;

        [Header("生成物体の親")]
        public Transform generatedParent;
    }

    [Header("生成するPrefab")]
    [SerializeField] private GameObject[] objectPrefabs;

    [Header("部屋の生成範囲")]
    [SerializeField] private RoomSpawnArea[] rooms = new RoomSpawnArea[4];

    [Header("生成設定")]
    [SerializeField] private int objectCount = 5;
    [SerializeField] private float minDistance = 1.0f;

    private int correctRoomNumber;

    public int CorrectRoomNumber => correctRoomNumber;

    public void GenerateRooms()
    {
        if (rooms == null || rooms.Length != 4 ||
            objectPrefabs == null || objectPrefabs.Length == 0)
        {
            Debug.LogError("部屋またはPrefabの設定を確認してください。");
            return;
        }

        foreach (RoomSpawnArea room in rooms)
        {
            if (room.spawnMin == null ||
                room.spawnMax == null ||
                room.generatedParent == null)
            {
                Debug.LogError("Min・Max・生成先を設定してください。");
                return;
            }
        }

        ClearGeneratedObjects();

        // 正解の部屋をランダム決定
        int answerIndex = UnityEngine.Random.Range(0, 4);

        // 物体が欠ける位置を決定
        int missingIndex = UnityEngine.Random.Range(0, objectCount);

        // 生成位置とPrefabを共通化
        Vector3[] positions = new Vector3[objectCount];
        GameObject[] prefabs = new GameObject[objectCount];

        for (int i = 0; i < objectCount; i++)
        {
            prefabs[i] = objectPrefabs[
                UnityEngine.Random.Range(0, objectPrefabs.Length)
            ];

            // Room01の範囲内でランダム位置を決定
            positions[i] = GetRandomPosition(rooms[0]);

            // 他の物体と近すぎる場合は再抽選
            int attempts = 0;

            while (IsTooClose(positions, i) && attempts < 50)
            {
                positions[i] = GetRandomPosition(rooms[0]);
                attempts++;
            }
        }

        // 4部屋に生成
        for (int roomIndex = 0; roomIndex < 4; roomIndex++)
        {
            for (int i = 0; i < objectCount; i++)
            {
                // 正解の部屋だけ1個生成しない
                if (roomIndex == answerIndex && i == missingIndex)
                    continue;

                // Room01を基準にした相対位置を計算
                Vector3 localRatio = GetNormalizedPosition(
                    rooms[0], positions[i]
                );

                // 各部屋の範囲に対応する位置を算出
                Vector3 min = Vector3.Min(
                    rooms[roomIndex].spawnMin.position,
                    rooms[roomIndex].spawnMax.position
                );

                Vector3 max = Vector3.Max(
                    rooms[roomIndex].spawnMin.position,
                    rooms[roomIndex].spawnMax.position
                );

                Vector3 spawnPosition = new Vector3(
                    Mathf.Lerp(min.x, max.x, localRatio.x),
                    Mathf.Lerp(min.y, max.y, localRatio.y),
                    Mathf.Lerp(min.z, max.z, localRatio.z)
                );

                Instantiate(
                    prefabs[i],
                    spawnPosition,
                    Quaternion.identity,
                    rooms[roomIndex].generatedParent
                );
            }
        }

        correctRoomNumber = answerIndex + 1;

        Debug.Log("正解の部屋：ROOM " + correctRoomNumber);
    }

    private Vector3 GetRandomPosition(RoomSpawnArea room)
    {
        Vector3 min = Vector3.Min(
            room.spawnMin.position,
            room.spawnMax.position
        );

        Vector3 max = Vector3.Max(
            room.spawnMin.position,
            room.spawnMax.position
        );

        return new Vector3(
            UnityEngine.Random.Range(min.x, max.x),
            UnityEngine.Random.Range(min.y, max.y),
            UnityEngine.Random.Range(min.z, max.z)
        );
    }

    private Vector3 GetNormalizedPosition(
        RoomSpawnArea room, Vector3 position)
    {
        Vector3 min = Vector3.Min(
            room.spawnMin.position,
            room.spawnMax.position
        );

        Vector3 max = Vector3.Max(
            room.spawnMin.position,
            room.spawnMax.position
        );

        return new Vector3(
            Mathf.InverseLerp(min.x, max.x, position.x),
            Mathf.InverseLerp(min.y, max.y, position.y),
            Mathf.InverseLerp(min.z, max.z, position.z)
        );
    }

    private bool IsTooClose(Vector3[] positions, int currentIndex)
    {
        for (int i = 0; i < currentIndex; i++)
        {
            if (Vector3.Distance(
                positions[i], positions[currentIndex]) < minDistance)
            {
                return true;
            }
        }

        return false;
    }

    private void ClearGeneratedObjects()
    {
        foreach (RoomSpawnArea room in rooms)
        {
            for (int i = room.generatedParent.childCount - 1; i >= 0; i--)
            {
                Destroy(room.generatedParent.GetChild(i).gameObject);
            }
        }
    }
}
