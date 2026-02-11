using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

public class MainSceneLoader : ISceneLoader
{
    public string SceneName => "MainScene";

    public void OnLoad(ISceneSystem sceneSystem)
    {
        // 2. 加载场景里的关键预制体（比如主 UI 或 游戏管理器）
        // 假设你有一个地址叫 "MainUIRoot" 的预制体
        sceneSystem.LoadAndInstantiatePrefab("MainUICanvas", null, (go) =>
        {
            Debug.Log(">>> MainUIRoot 加载并实例化完成 <<<");

            // 1. 找到 MainUIPanel 节点并挂载脚本
            Transform mainPanelTrans = go.transform.Find("Bg/MainUIPanel");
            if (mainPanelTrans != null)
            {
                var mainUI = mainPanelTrans.gameObject.AddComponent<MainUIPanel>();
                // 3. 注册并准备逻辑
                SimpleUIManager.Instance.Register("MainUIPanel", mainUI); 

                Debug.Log(">>>  找到 MainUIPanel，并挂载了 脚本 <<<");
            }
            else
            {
                Debug.Log(">>> 没找到 MainUIPanel <<<");
            }

            // --- 2. 注册 ItemSelectPanel (新增部分) ---
            // 假设你在 Prefab 里的路径是 Bg/ItemSelectPanel
            Transform itemPanelTrans = go.transform.Find("Item/ItemSelectPanel");
            if (itemPanelTrans != null)
            {
                var itemUI = itemPanelTrans.gameObject.AddComponent<ItemSelectPanel>();
                SimpleUIManager.Instance.Register("ItemSelectPanel", itemUI);
                Debug.Log(">>> ItemSelectPanel 注册成功 <<<");
            }
            else
            {
                Debug.LogError(">>> 警告：没找到 ItemSelectPanel 节点，请检查路径 <<<");
            }


            // --- 重点：通过管理器来开启第一个面板 ---
            // 这样 mCurrentPanel 就会被正确赋值为 MainUIPanel
            SimpleUIManager.Instance.OpenPanel("MainUIPanel");


        });
    }
}
