using System.Collections.Generic;

namespace BT
{
    /// <summary>
    /// ノードの基底クラス
    /// </summary>
    public abstract class BTBase
    {
        /// <summary>
        /// ノードについてのデータ
        /// </summary>
        public BTNodeData Data;

        /// <summary>
        /// このノードにつなげっている子ノード
        /// </summary>
        public List<BTBase> ConnectionNodeList;

        /// <summary>
        /// ノードの状態
        /// </summary>
        public BTStatus Status { get { return status; } set { status = value; } }

        private BTStatus status;

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public BTBase()
        {
            ConnectionNodeList = new List<BTBase>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data"></param>
        /// <param name="traverseRunning"></param>
        /// <returns></returns>
        public abstract BTStatus Exec(BTData data, bool traverseRunning);

		/// <summary>
		/// ノードの状態を待機状態にする
		/// </summary>
		/// <param name="forceInit"></param>
		public virtual void Reset(bool forceInit = false)
		{
			if (forceInit || Status != BTStatus.Running)
			{
				Status = BTStatus.Ready;
			}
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
