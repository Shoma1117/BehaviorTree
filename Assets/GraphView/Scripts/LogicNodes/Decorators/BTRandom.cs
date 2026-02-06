using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BT
{
    //子ノードからランダムで一つ探索する
    public class BTRandom : BTDecorator
    {
        /// <summary>
        /// 実行
        /// </summary>
        /// <param name="data"></param>
        /// <param name="traverseRunning"></param>
        /// <returns></returns>
        public override BTStatus Exec(BTData data, bool traverseRunning)
        {
            //子ノードが無ければ失敗
            Status = BTStatus.Failure;
            if (ConnectionNodeList == null || ConnectionNodeList.Count <= 0)
            {
                return Status;
            }

            //子ノードに実行中のものがあればそれを実行する
            if (traverseRunning)
            {
                foreach (var node in ConnectionNodeList)
                {
                    if (node.Status == BTStatus.Running)
                    {
                        Status = node.Exec(data, traverseRunning);
                    }
                }
                return Status;
            }

            //ランダムに1つ選んで実行する
            int outputCount = ConnectionNodeList.Count;
            int decide = UnityEngine.Random.Range(0, outputCount);
            
            Status = ConnectionNodeList[decide].Exec(data, traverseRunning);
            return Status;
        }

		/// <summary>
		/// Jsonにして保存する
		/// </summary>
		/// <returns></returns>
		public override string ToJson()
        {
			BTParameterList list = new BTParameterList();
            return JsonUtility.ToJson(list);
        }

		/// <summary>
		/// Jsonを復元する
		/// </summary>
		/// <param name="json"></param>
		public override void FromJson(string json)
        {
            
        }
    }
}
