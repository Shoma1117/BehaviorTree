using System;
using System.ComponentModel;
using System.Collections.Generic;
using UnityEngine;

namespace BT
{
    [Serializable]
    public class BTParamter
    {
        public string Name;
        public string Typename;
        public string Value;
    }

    [Serializable]
    public class BTParameterList
    {
        public List<BTParamter> ParameterList = new List<BTParamter>();

        public T GetValue<T>(string name)
        {
            foreach (var t in ParameterList)
            {
                if (t.Name == name)
                {
                    var converter = TypeDescriptor.GetConverter(typeof(T));
                    if (converter != null)
                    {
                        //ConvertFromString(string text)の戻りは object なので T型でキャストする
                        return (T)converter.ConvertFromString(t.Value);
                    }
                }
            }
            return default(T);
        }
    }

    /// <summary>
    /// 様々なデータを持つクラス
    /// </summary>
    public class BTData
    {
        public Transform self;
        public List<Transform> transformList;
        public Dictionary<string, string> paramDict = new Dictionary<string, string>();
        public BTAction runningAction;

        /// <summary>
        /// nameをT型にキャストし、返す
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="name"></param>
        /// <returns></returns>
        public T GetValue<T>(string name)
        {
            if (paramDict.TryGetValue(name, out var val))
            {
                TypeConverter converter = TypeDescriptor.GetConverter(typeof(T));
                if (converter != null)
                {
                    //ConvertFromString(string text)の戻りは object なので T型でキャストする
                    return (T)converter.ConvertFromString(val);
                }
            }
            return default(T);
        }

        public void SetValue(string name, string value)
        {
            paramDict[name] = value;
        }

        /// <summary>
        /// 引数の名前と一致する名前のTransformを取得
        /// </summary>
        /// <param name="targetName"></param>
        /// <returns></returns>
        public Transform GetTransform(string targetName)
        {
            if (transformList == null) return null;

            foreach (var trans in transformList)
            {
                if (targetName == trans.name)
                {
                    return trans;
                }
            }
            return null;
        }
    }

    /// <summary>
    /// ノードについての情報を持つクラス
    /// </summary>
    [Serializable]
    public class BTNodeData
    {
        public string Guid;
        public BTNodeType NodeType;
        public int Priority;
        public Vector2 Position;

        public string parameterJson;
    }

    /// <summary>
    /// Edgeについての情報を持つクラス
    /// </summary>
    [Serializable]
    public class BTEdgeData
    {
        [SerializeField] public string fromNodeGuid;
        [SerializeField] public string toNodeGuid;
    }
}
