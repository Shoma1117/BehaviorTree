using UnityEngine.UIElements;
using UnityEditor.UIElements;
using UnityEditor.Experimental.GraphView;

namespace BT
{
    /// <summary>
    /// ノードの基底クラス
    /// </summary>
    public class BTNode : Node
    {
		/// <summary>
		/// 重複することがない一意のID
		/// </summary>
		private string guid;
		public string Guid
		{
			get { return guid; }
			set { guid = value; }
		}

        public int Priority;

        public BTNodeType NodeType;

		/// <summary>
		/// 入力用のテキストフィールド
		/// </summary>
        protected IntegerField priorityField;

		/// <summary>
		/// コンストラクタ
		/// </summary>
		public BTNode()
		{
			title = "BTNode";

			guid = System.Guid.NewGuid().ToString("N");
			priorityField = new IntegerField();
			priorityField.RegisterValueChangedCallback(value => Priority = value.newValue);
			mainContainer.Add(priorityField);
		}

		/// <summary>
		/// ScriptableObjectの読み込みで使用する。継承先で実装
		/// </summary>
		/// <returns></returns>
		public virtual string ToJson()
        {
            return "";
        }

		/// <summary>
		/// ScriptableObjectの保存で使用する。継承先で実装
		/// </summary>
		/// <returns></returns>
		public virtual void FromJson(string json)
        {
        }
    }
}