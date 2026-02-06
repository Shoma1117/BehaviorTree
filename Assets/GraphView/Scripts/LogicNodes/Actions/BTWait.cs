using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BT
{
    /// <summary>
    /// 指定秒数待機する
    /// </summary>
    public class BTWait : BTAction
    {
        /// <summary>
        /// 待機する時間
        /// </summary>
        public float waitTime;

        /// <summary>
        /// 経過時間
        /// </summary>
        private float elapsedTime;

        /// <summary>
        /// 実行する
        /// </summary>
        /// <param name="data"></param>
        /// <param name="traverseRunning"></param>
        /// <returns></returns>
		public override BTStatus Exec(BTData data, bool traverseRunning)
		{
            //指定時間待機したら成功を返す
			data.runningAction = this;
			Status = elapsedTime >= waitTime ? BTStatus.Success : BTStatus.Running;
			if (Status == BTStatus.Success)
			{
				elapsedTime = 0f;
			}
			return Status;
		}

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="data"></param>
		public override void OnUpdate(BTData data)
        {
            //時間を経過させる
            elapsedTime += Time.deltaTime;
        }

		/// <summary>
		/// Jsonにして保存する
		/// </summary>
		/// <returns></returns>
		public override string ToJson()
        {
			BTParameterList list = new BTParameterList();
            list.ParameterList.Add(new BTParamter() { Name = "Wait", Value = waitTime.ToString() });
            return JsonUtility.ToJson(list);
        }

		/// <summary>
		/// Jsonを復元する
		/// </summary>
		/// <param name="json"></param>
		public override void FromJson(string json)
        {
			BTParameterList list = JsonUtility.FromJson<BTParameterList>(json);
            if (list != null)
            {
                waitTime = list.GetValue<float>("Wait");
            }
        }
    }
}