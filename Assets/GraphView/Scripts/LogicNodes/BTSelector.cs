using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BT
{
    /// <summary>
    /// 優先順位の高いものから探索する。失敗したら次を探索。
    /// </summary>
    public class BTSelector : BTBase
    {
        /// <summary>
        /// 実行
        /// </summary>
        /// <param name="data"></param>
        /// <param name="traverseRunning"></param>
        /// <returns></returns>
        public override BTStatus Exec(BTData data, bool traverseRunning)
        {
            //優先度順でソート
            ConnectionNodeList.Sort((a, b) => b.Data.Priority - a.Data.Priority);
            Status = BTStatus.Failure;
            foreach (var node in ConnectionNodeList)
            {
                //子ノードを実行
                Status = node.Exec(data, traverseRunning);

                if (Status == BTStatus.Success || Status == BTStatus.Running)
                {
                    return Status;
                }
            }
            return Status;
        }
    }

}