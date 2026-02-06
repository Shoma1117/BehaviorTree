using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BT
{
    /// <summary>
    /// 目標のタイプ
    /// </summary>
    public enum CheckTarget : int
    {
        Point,
        Character,
    }

    /// <summary>
    /// どのように距離の判定を行うのか
    /// </summary>
    public enum CheckType : int
    {
        /// <summary>
        /// 未満
        /// </summary>
        Less,

        /// <summary>
        /// 以下
        /// </summary>
        LessEqual,

        /// <summary>
        /// より大きい
        /// </summary>
        Greater,

        /// <summary>
        /// 以上
        /// </summary>
        GreaterEqual,

        /// <summary>
        /// 同値
        /// </summary>
        Equal,

        /// <summary>
        /// 同値じゃない
        /// </summary>
        NotEqual,
    }

    public class BTCheckDistance : BTDecorator
    {
        public CheckType checkType = CheckType.Less;
        public string targetName;
        public float distance = 0f;

        /// <summary>
        /// 実行する
        /// </summary>
        /// <param name="data"></param>
        /// <param name="traverseRunning"></param>
        /// <returns></returns>
        public override BTStatus Exec(BTData data, bool traverseRunning)
        {
            //子ノードが無ければ失敗
            BTStatus prevStatus = Status;
            Status = BTStatus.Failure;
            if (ConnectionNodeList == null || ConnectionNodeList.Count <= 0)
            {
                return Status;
            }

            //目標のTransformを取得
            string searchName = data.GetValue<string>(targetName);
            Transform target = data.GetTransform(searchName);
            if (target == null)
            {
                return Status;
            }

            //距離の取得
            float dist = Vector3.Distance(target.position, data.self.position);

            //距離のチェック。真なら優先順位の高いノード、偽なら低いノードを探索
            if (CheckDistance(dist))
            {
                Status = ConnectionNodeList[0].Exec(data, traverseRunning);
            }
            else if (traverseRunning && prevStatus == BTStatus.Running)
            {
                Status = BTStatus.Success;
            }
            else if (ConnectionNodeList.Count == 1 || ConnectionNodeList[1] == null)
            {
                Status = BTStatus.Failure;
            }
            else
            {
                Status = ConnectionNodeList[1].Exec(data, traverseRunning);
            }

            return Status;
        }

        /// <summary>
        /// 距離のチェック
        /// </summary>
        /// <param name="dist"></param>
        /// <returns></returns>
        private bool CheckDistance(float dist)
        {
            switch (checkType)
            {
                case CheckType.Equal:
                    return dist == distance;
                case CheckType.NotEqual:
                    return dist != distance;
                case CheckType.Less:
                    return dist < distance;
                case CheckType.LessEqual:
                    return dist <= distance;
                case CheckType.Greater:
                    return dist > distance;
                case CheckType.GreaterEqual:
                    return dist >= distance;
                default:
                    return false;
            }
        }

		/// <summary>
		/// Jsonにして保存する
		/// </summary>
		/// <returns></returns>
		public override string ToJson()
        {
			BTParameterList list = new BTParameterList();
            list.ParameterList.Add(new BTParamter() { Name = "CheckType", Value = ((int)checkType).ToString() });
            list.ParameterList.Add(new BTParamter() { Name = "TargetName", Value = targetName });
            list.ParameterList.Add(new BTParamter() { Name = "Distance", Value = distance.ToString() });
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
                checkType = (CheckType)list.GetValue<int>("CheckType");
                targetName = list.GetValue<string>("TargetName");
                distance = list.GetValue<float>("Distance");
            }
        }
    }
}
