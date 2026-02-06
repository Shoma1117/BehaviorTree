using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BT
{
    /// <summary>
    /// BehaviourTreeを実行するクラス
    /// </summary>
    public class BTGraph
    {
        private BTStart start;
        private List<BTBase> btList;
        private BTStatus status = BTStatus.Ready;

        /// <summary>
        /// 初期化
        /// </summary>
        /// <param name="list"></param>
        public void Init(List<BTBase> list)
        {
            btList = list;
            start = GetStart();
        }

        /// <summary>
        /// ノードのリストからStartNodeを取得する
        /// </summary>
        /// <returns></returns>
        public BTStart GetStart()
        {
            BTStart s = null;
            foreach (var n in btList)
            {
                s = n as BTStart;
                if (s != null)
                {
                    return s;
                }
            }
            return null;
        }

        /// <summary>
        /// ノードの状態をリセットする
        /// </summary>
        /// <param name="forceReset"></param>
        public void Reset(bool forceReset = false)
        {
            foreach (var n in btList)
            {
                n.Reset(forceReset);
            }
        }

        /// <summary>
        /// 実行する
        /// </summary>
        /// <param name="data"></param>
        public void Exec(BTData data)
        {
            if (start != null)
            {
                data.runningAction = null;
                Reset(status != BTStatus.Running);
                status = start.Exec(data, status == BTStatus.Running);
            }
        }
    }
}
