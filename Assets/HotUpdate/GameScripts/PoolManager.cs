using System.Collections.Generic;
using UnityEngine;
using QFramework;

public class PoolManager : MonoSingleton<PoolManager>
{
    private Dictionary<string, Stack<GameObject>> mPoolDict = new Dictionary<string, Stack<GameObject>>();

    // 专门建一个隐藏的父节点，存放回收掉的物体，防止场景凌乱
    private Transform mPoolRoot;

    public GameObject Allocate(GameObject template, Transform parent = null)
    {
        if (template == null) return null;

        string key = template.name;

        if (!mPoolDict.ContainsKey(key))
            mPoolDict[key] = new Stack<GameObject>();

        GameObject go;
        if (mPoolDict[key].Count > 0)
        {
            go = mPoolDict[key].Pop();
        }
        else
        {
            go = Instantiate(template);
            go.name = key; // 保持 ID 一致
        }

        go.transform.SetParent(parent);
        go.SetActive(true);
        return go;
    }

    public void Recycle(GameObject go)
    {
        if (go == null) return;

        string key = go.name;

        // --- 核心加固：防止重复回收 ---
        if (mPoolDict.ContainsKey(key) && mPoolDict[key].Contains(go))
        {
            //Debug.LogWarning($"物体 {go.name} 已经被回收过了，请检查代码逻辑！");
            return;
        }

        go.SetActive(false);

        // 如果没有 Root，创建一个，并确保切换场景不销毁（可选）
        if (mPoolRoot == null) mPoolRoot = new GameObject("PoolRoot").transform;
        go.transform.SetParent(mPoolRoot);

        if (!mPoolDict.ContainsKey(key))
            mPoolDict[key] = new Stack<GameObject>();

        mPoolDict[key].Push(go);
    }
}