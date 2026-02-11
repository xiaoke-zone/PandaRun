using QFramework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

public class GameSceneLoader : ISceneLoader
{
    public string SceneName => "GameScene";

    public void OnLoad(ISceneSystem sceneSystem)
    {
        
        // 2. 加载场景里的关键预制体（比如主 UI 或 游戏管理器）
        // 假设你有一个地址叫 "BattleCanvas" 的预制体
        sceneSystem.LoadAndInstantiatePrefab("BattleCanvas", null, (go) =>
        {
            Debug.Log(">>> BattleCanvas 加载并实例化完成 <<<");

            // 1. 找到 MainUIPanel 节点并挂载脚本
            Transform battlePanelTrans = go.transform.Find("Battle/BattlePanel");
            if (battlePanelTrans != null)
            {
                var battleUI = battlePanelTrans.gameObject.AddComponent<BattlePanel>();
                // 3. 注册并准备逻辑
                SimpleUIManager.Instance.Register("BattlePanel", battleUI);
                 
                Debug.Log(">>>  找到 BattlePanel，并挂载了 脚本 <<<");
            }

            // 1. 找到 MainUIPanel 节点并挂载脚本
            Transform gameResultPanelTrans = go.transform.Find("GameOver/GameResultPanel");
            if (gameResultPanelTrans != null)
            {
                var gameResultUI = gameResultPanelTrans.gameObject.AddComponent<GameResultPanel>();
                // 3. 注册并准备逻辑
                SimpleUIManager.Instance.Register("GameResultPanel", gameResultUI);

                Debug.Log(">>>  找到 GameResultPanel，并挂载了 脚本 <<<");
            }



            // --- 重点：通过管理器来开启第一个面板 --- 
            //SimpleUIManager.Instance.ShowPanel("BattlePanel");

            SimpleUIManager.Instance.OpenPanel("BattlePanel");
        });

        // 在 GameSceneLoader 回调中
        GameObject roadLoaderGo = GameObject.Find("RoadLoader"); // 假设场景中已有此节点
        if (roadLoaderGo != null)
        { 
            var loader = roadLoaderGo.AddComponent<RoadLoader>();
            roadLoaderGo.SetActive(true); // 确保物体是激活的
            loader.enabled = true;        // 确保脚本是启用的
        }


        sceneSystem.LoadAndInstantiatePrefab("PandaPlayer", null, (pandaGo) =>
        {
            // 挂载控制器
            var controller = pandaGo.AddComponent<PandaController>();

            // 如果需要相机跟随，可以把 pandaGo 传给相机脚本
            //Camera.main.gameObject.AddComponent<CameraFollow>().Target = pandaGo.transform;

            // 2. 找到主相机并挂载跟随脚本
            Camera mainCam = Camera.main;
            if (mainCam != null)
            {
                // 动态挂载
                var followScript = mainCam.gameObject.AddComponent<CameraFollow>();
                // 初始化目标
                followScript.Init(pandaGo.transform);

                Debug.Log(">>> 摄像机已锁定熊猫 <<<");
            }
        });

        // 加载完金币预制体后
        sceneSystem.LoadAndInstantiatePrefab("CoinPrefab", null, (prefabGo) =>
        {
            // 1. 设置为隐藏，作为池子的模板
            prefabGo.SetActive(false);

            // 2. 创建生成器（如果场景中没有的话）
            GameObject genObj = new GameObject("CoinGenerator");
            var generator = genObj.AddComponent<CoinGenerator>();

            // 3. 赋值模板
            generator.CoinPrefab = prefabGo;
        });


    }
}
