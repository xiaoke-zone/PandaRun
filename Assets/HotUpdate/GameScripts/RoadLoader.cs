using UnityEngine;
using QFramework;
using System.Collections.Generic;

public class RoadLoader : MonoBehaviour, IController
{
    private List<Transform> mRoads = new List<Transform>();
    private float mRoadLength = 160f;
    private Transform mPandaTrans;

    private int mBackIndex = 0;
    private float mSpawnThresholdZ = 160f;

    public IArchitecture GetArchitecture() => GameApp.Interface;

 

    void Start()
    { 

        // 1. 获取子物体引用（加入判空检查）
        string[] names = { "Pattern_1A", "Pattern_1B", "Pattern_1C" };
        foreach (var n in names)
        {
            var trans = transform.Find(n);
            if (trans != null)
            {
                mRoads.Add(trans); 
            } 
        }

        // 2. 获取熊猫引用
        var pandaObj = GameObject.FindWithTag("Player");
        if (pandaObj != null)
        {
            mPandaTrans = pandaObj.transform; 
        } 

        mSpawnThresholdZ = mRoadLength;
    }

    void Update()
    {
        // 持续打印直到找到熊猫
        if (mPandaTrans == null)
        {
            var pandaObj = GameObject.FindWithTag("Player");
            if (pandaObj != null)
            {
                mPandaTrans = pandaObj.transform; 
            }
            return;
        }

        // 核心逻辑判断
        if (mPandaTrans.position.z > mSpawnThresholdZ)
        { 
            RelocateRoad();
        }

       
    }

    private void RelocateRoad()
    {
        int frontIndex = (mBackIndex + 2) % 3;
        float newZ = mRoads[frontIndex].position.z + mRoadLength;

        Vector3 targetPos = mRoads[mBackIndex].position;
        targetPos.z = newZ;
        mRoads[mBackIndex].position = targetPos;

        //RefreshRoadContent(mRoads[mBackIndex]);
         

        mBackIndex = (mBackIndex + 1) % 3;
        mSpawnThresholdZ += mRoadLength;
    }

    private void RefreshRoadContent(Transform road)
    {
        int resetCount = 0;
        foreach (Transform child in road)
        {
            //if (child.CompareTag("Coin") || child.CompareTag("Obstacle"))
            //{
            //    child.gameObject.SetActive(true);
            //    resetCount++;
            //}

            resetCount++;
        } 
    }
}