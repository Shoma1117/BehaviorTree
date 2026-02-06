namespace BT
{
    /// <summary>
    /// アクションノードの基底クラス
    /// </summary>
    public abstract class BTAction : BTBase
    {
        public abstract void OnUpdate(BTData data);
    }

}