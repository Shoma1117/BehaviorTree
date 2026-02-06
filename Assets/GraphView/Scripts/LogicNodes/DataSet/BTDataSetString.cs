using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BT
{
    /// <summary>
    /// キーを指定して値を代入する
    /// </summary>
    public class BTDataSetString : BTDataSet
    {
        public string key = "";
        public string value = "";

        /// <summary>
        /// データをセットし、子ノードの結果を返す
        /// </summary>
        /// <param name="data"></param>
        /// <param name="traverseRunning"></param>
        /// <returns></returns>
        public override BTStatus Exec(BTData data, bool traverseRunning)
        {
            //子ノードがないなら失敗
            Status = BTStatus.Failure;
            if (ConnectionNodeList == null || ConnectionNodeList.Count <= 0)
            {
                return Status;
            }

            //データをセット
            data.SetValue(key, value);

            //子ノード実行
            Status = ConnectionNodeList[0].Exec(data, traverseRunning);
            return Status;
        }

		/// <summary>
		/// Jsonにして保存する
		/// </summary>
		/// <returns></returns>
		public override string ToJson()
        {
			BTParameterList list = new BTParameterList();
            list.ParameterList.Add(new BTParamter() { Name = "Key", Value = key });
            list.ParameterList.Add(new BTParamter() { Name = "Value", Value = value });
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
                key = list.GetValue<string>("Key");
                value = list.GetValue<string>("Value");
            }
        }
    }
}
