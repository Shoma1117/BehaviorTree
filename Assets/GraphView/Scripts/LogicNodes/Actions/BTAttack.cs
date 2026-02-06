using UnityEngine;

namespace BT
{
    /// <summary>
    /// 対象に攻撃する
    /// </summary>
    public class BTAttack : BTAction
    {
        /// <summary>
        /// 対象の名前
        /// </summary>
        public string targetName;

        /// <summary>
        /// クールタイム
        /// </summary>
        public float coolTime;

        /// <summary>
        /// 再び攻撃できるようになるまでの時間
        /// </summary>
        private float beforeTime;

        /// <summary>
        /// クールタイムの時間を計算し、攻撃する
        /// </summary>
        /// <param name="data"></param>
        /// <param name="traverseRunning"></param>
        /// <returns></returns>
        public override BTStatus Exec(BTData data, bool traverseRunning)
        {
            //クールタイムの計算
            data.runningAction = this;
            float d = Time.realtimeSinceStartup - beforeTime;
            Status = coolTime <= d ? BTStatus.Success : BTStatus.Running;

            //攻撃する
            if (Status == BTStatus.Success)
            {
                beforeTime = Time.realtimeSinceStartup;
                Vector3 p = GetTargetPos(data);
                var script = data.self.GetComponent<IAttackable>();
                script?.Attack(p);
            }
            
            return Status;
        }

        public override void OnUpdate(BTData data)
        {
            
        }

        /// <summary>
        /// ターゲットの座標を得る
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        private Vector3 GetTargetPos(BTData data)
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
            list.ParameterList.Add(new BTParamter() { Name = "CoolTime", Value = coolTime.ToString() });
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
                coolTime = list.GetValue<float>("CoolTime");
            }
        }
    }

}