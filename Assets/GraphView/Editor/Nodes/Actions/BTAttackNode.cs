using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEditor.Experimental.GraphView;
using UnityEditor.UIElements;

namespace BT
{
    /// <summary>
    /// 攻撃ノード
    /// </summary>
    public class BTAttackNode : BTActionNode
    {
        private TextField targetField;
        private FloatField coolTimeField;
        public BTAttack data;

		public BTAttackNode() : base()
		{
			data = new BTAttack();

			NodeType = BTNodeType.Attack;
			title = "BTAttack";

            //ターゲットの名前の入力欄を生成
			targetField = new TextField();
			targetField.RegisterValueChangedCallback(v => data.targetName = v.newValue);
			mainContainer.Add(targetField);

            //クールタイムの入力欄を生成
			coolTimeField = new FloatField();
			coolTimeField.RegisterValueChangedCallback(v => data.coolTime = v.newValue);
			mainContainer.Add(coolTimeField);
		}

		public override string ToJson()
        {
            return data.ToJson();
        }

        public override void FromJson(string json)
        {
            data.FromJson(json);
            targetField.value = data.targetName;
            coolTimeField.value = data.coolTime;
            priorityField.value = Priority;
        }
    }
}
