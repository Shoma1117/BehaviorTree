using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BT
{
    /// <summary>
    /// 木構造の起点で最初に処理するノード
    /// </summary>
    public class BTStart : BTBase
    {
        public override BTStatus Exec(BTData data, bool traverseRunning)
        {
            Status = BTStatus.Failure;
            if (ConnectionNodeList.Count == 1)
            {
                Status =  ConnectionNodeList[0].Exec(data, traverseRunning);
            }
            return Status;
        }
    }
}