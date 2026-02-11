using UnityEngine;
using QFramework;
using System.Collections.Generic;

public class CoinGenerator : MonoBehaviour, IController
{
    [Header("配置参数")]
    public GameObject CoinPrefab;
    public float SpawnAheadDistance = 50f;
    public float RecycleBehindDistance = 10f;

    private float[] mLanes = { -2f, 0f, 2f };
    private Transform mPandaTrans;
    private float mNextSpawnZ = 10f;
    private List<GameObject> mActiveCoins = new List<GameObject>();

    public IArchitecture GetArchitecture() => GameApp.Interface;

    void Start()
    {
        var pandaObj = GameObject.FindWithTag("Player");
        if (pandaObj != null) mPandaTrans = pandaObj.transform;
        mNextSpawnZ = mPandaTrans != null ? mPandaTrans.position.z + 15f : 15f;
    }

    void Update()
    {
        if (mPandaTrans == null)
        {
            var pandaObj = GameObject.FindWithTag("Player");
            if (pandaObj != null) mPandaTrans = pandaObj.transform;
            return;
        }

        // 当需要生成时，随机选一个“图案”生成
        while (mPandaTrans.position.z + SpawnAheadDistance > mNextSpawnZ)
        {
            SpawnRandomPattern();
            // 每组图案之间留出 8-12 米的间距
            mNextSpawnZ += Random.Range(8f, 12f);
        }

        HandleRecycle();
    }

    private void SpawnRandomPattern()
    {
        int type = Random.Range(0, 3); // 随机选一种阵型
        float targetX = mLanes[Random.Range(0, mLanes.Length)];

        switch (type)
        {
            case 0: // 直线阵型：一列 5 个
                SpawnLine(targetX, 5);
                break;
            case 1: // 锯齿/对角线阵型
                SpawnDiagonal();
                break;
            case 2: // 双列阵型
                SpawnDoubleLine();
                break;
        }
    }

    // --- 图案的具体实现 ---

    // 1. 在指定轨道生成一列金币
    private void SpawnLine(float x, int count)
    {
        for (int i = 0; i < count; i++)
        {
            CreateCoin(x, mNextSpawnZ + (i * 2f)); // 每个金币间隔 2 米
        }
        mNextSpawnZ += (count * 2f);
    }

    // 2. 对角线阵型 (从左到右或从右到左)
    private void SpawnDiagonal()
    {
        bool leftToRight = Random.value > 0.5f;
        for (int i = 0; i < 3; i++)
        {
            float x = leftToRight ? mLanes[i] : mLanes[2 - i];
            CreateCoin(x, mNextSpawnZ + (i * 3f));
        }
        mNextSpawnZ += 9f;
    }

    // 3. 双列并行 (比如左边和右边同时有)
    private void SpawnDoubleLine()
    {
        float x1 = mLanes[0];
        float x2 = mLanes[2];
        for (int i = 0; i < 4; i++)
        {
            CreateCoin(x1, mNextSpawnZ + (i * 2f));
            CreateCoin(x2, mNextSpawnZ + (i * 2f));
        }
        mNextSpawnZ += 8f;
    }

    // 统一底层调用 PoolManager
    private void CreateCoin(float x, float z)
    {
        if (CoinPrefab == null) return;
        GameObject coin = PoolManager.Instance.Allocate(CoinPrefab, this.transform);
        coin.transform.position = new Vector3(x, 1.0f, z);
        mActiveCoins.Add(coin);
    }

    private void HandleRecycle()
    {
        for (int i = mActiveCoins.Count - 1; i >= 0; i--)
        {
            GameObject coin = mActiveCoins[i];
            if (coin == null) { mActiveCoins.RemoveAt(i); continue; }

            if (coin.transform.position.z < mPandaTrans.position.z - RecycleBehindDistance || !coin.activeSelf)
            {
                PoolManager.Instance.Recycle(coin);
                mActiveCoins.RemoveAt(i);
            }
        }
    }
}