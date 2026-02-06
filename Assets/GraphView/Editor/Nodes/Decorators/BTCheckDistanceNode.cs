using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEditor.UIElements;
using UnityEditor.Experimental.GraphView;

namespace BT
{
    /// <summary>
    /// 距離判定のノード
    /// </summary>
    public class BTCheckDistanceNode : BTDecoratorNode
    {
        private EnumField checkTypeField;
        private TextField targetNameField;
        private FloatField distanceField;

        public BTCheckDistance data;

        public BTCheckDistanceNode() : base()
        {
            data = new BTCheckDistance();

            NodeType = BTNodeType.CheckDistance;
            title = "BTCheckDistance";

            //どのように距離を判定するのか決めるenumの入力欄生成
            checkTypeField = new EnumField();
            checkTypeField.Init(data.checkType);
            checkTypeField.RegisterValueChangedCallback(v => data.checkType = (CheckType)v.newValue);
            mainContainer.Add(checkTypeField);

            //目標の名前入力欄生成
            targetNameField = new TextField();
            targetNameField.RegisterValueChangedCallback(v => data.targetName = v.newValue);
            mainContainer.Add(targetNameField);

            //距離の入力欄生成
            distanceField = new FloatField();
            distanceField.RegisterValueChangedCallback(v => data.distance = v.newValue);
            mainContainer.Add(distanceField);
        }

        public override string ToJson()
        {
            return data.ToJson();
        }

        public override void FromJson(string json)
        {
            data.FromJson(json);
            checkTypeField.value = data.checkType;
            targetNameField.value = data.targetName;
            distanceField.value = data.distance;
            priorityField.value = Priority;
        }
    }
}
