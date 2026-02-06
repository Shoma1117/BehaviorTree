using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BT
{
    /// <summary>
    /// 子ノードを順番に実行するシーケンスノード。１つでも失敗を返したら打ち切り
    /// </summary>
    public class BTSequence : BTBase
    {
        private int runningIndex = 0;

        public override BTStatus Exec(BTData data, bool traverseRunning)
        {
            //優先度でソート
            ConnectionNodeList.Sort((a, b) => b.Data.Priority - a.Data.Priority);
            Status = BTStatus.Success;
            int startIndex = traverseRunning ? runningIndex : 0;

            //子ノードの探索
            for (int i = startIndex; i < ConnectionNodeList.Count; i++)
            {
                runningIndex = i;
                BTBase node = ConnectionNodeList[i];
                Status = node.Exec(data, traverseRunning);

                //失敗したら打ち切る
                if (Status != BTStatus.Success)
                {
                    return Status;
                }
            }
            return Status;
        }
    }
}
