using UnityEngine;

namespace BT
{
    /// <summary>
    /// 移動する
    /// </summary>
    public class BTMove : BTAction
    {
        /// <summary>
        /// 目標の名前
        /// </summary>
        public string targetName;

        /// <summary>
        /// 実行する
        /// </summary>
        /// <param name="data"></param>
        /// <param name="traverseRunning"></param>
        /// <returns></returns>
        public override BTStatus Exec(BTData data, bool traverseRunning)
        {
            data.runningAction = this;
            Status = BTStatus.Running;
            return Status;
        }

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="data"></param>
        public override void OnUpdate(BTData data)
        {
            Vector3 goal = GetGoalPos(data);
            Transform trans = data.self;
            Vector3 dir = goal - trans.position;
            trans.LookAt(trans.position + dir);
            trans.position += 2f * Time.deltaTime * dir.normalized;
        }

        /// <summary>
        /// 目標地点の座標を取得
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        private Vector3 GetGoalPos(BTData data)
        {
            string pointName = data.GetValue<string>(targetName);
            Transform trans = data.GetTransform(pointName);
            return trans != null ? trans.position : Vector3.zero;
        }

		/// <summary>
		/// Jsonにして保存する
		/// </summary>
		/// <returns></returns>
		public override string ToJson()
        {
			BTParameterList list = new BTParameterList();
            list.ParameterList.Add(new BTParamter() { Name = "Target", Value = targetName });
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
                targetName = list.GetValue<string>("Target");
            }
        }
    }

}