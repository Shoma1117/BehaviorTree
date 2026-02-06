using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEditor;
using UnityEditor.Experimental.GraphView;

namespace BT
{
    /// <summary>
    /// セーブとロードの処理を行うクラス
    /// </summary>
    public static class BTGraphSaveUtility
    {
        /// <summary>
        /// 作成したBehaviourTreeのノード情報をScriptableObjectにして保存する
        /// </summary>
        /// <param name="filename"></param>
        /// <param name="graphView"></param>
        public static void Save(string filename, GraphView graphView)
        {
            List<Edge> edges = graphView.edges.ToList();

			//Nodeの内からBTNodeを継承したものを抽出する
			BTGraphDataContainer graphData = ScriptableObject.CreateInstance<BTGraphDataContainer>();
            foreach (var edge in edges)
            {
				BTNode outputNode = edge.output.node as BTNode;
				BTNode inputNode = edge.input.node as BTNode;

                graphData.Edges.Add(new BTEdgeData()
                {
                    fromNodeGuid = outputNode.Guid,
                    toNodeGuid = inputNode.Guid
                });
            }

            //Node情報を登録する
            List<BTNode> nodes = GetNodes(graphView);
            foreach (var node in nodes)
            {
                graphData.Nodes.Add(new BTNodeData()
                {
                    Guid = node.Guid,
                    Position = node.GetPosition().position,
                    NodeType = node.NodeType,
                    Priority = node.Priority,
                    parameterJson = node.ToJson(),
                }); ;
            }

            //保存する
            if (!AssetDatabase.IsValidFolder("Assets/Resources"))
            {
                AssetDatabase.CreateFolder("Assets", "Resources");
            }

            AssetDatabase.CreateAsset(graphData, $"Assets/Resources/{filename}.asset");
            AssetDatabase.SaveAssets();
        }

        /// <summary>
        /// ノード情報を持つScriptableObjectを読み込む
        /// </summary>
        /// <param name="filename"></param>
        /// <param name="graphView"></param>
        public static void Load(string filename, GraphView graphView)
        {
            var graphData = Resources.Load<BTGraphDataContainer>(filename);
            if (graphData == null)
            {
                EditorUtility.DisplayDialog("File not found!", $"{filename} does not exist", "OK");
                return;
            }

            ClearGraph(graphView);
            CreateNodes(graphView, graphData);
            CreateEdges(graphView, graphData);
            ApplyExpandedState(graphView, graphData);
        }

        private static List<BTNode> GetNodes(GraphView graphView)
        {
			List<BTNode> list = new List<BTNode>();
            foreach (Node n in graphView.nodes.ToList())
            {
                BTNode bt = n as BTNode;
                if (bt != null)
                {
                    list.Add(bt);
                }
            }
            return list;
        }

        /// <summary>
        /// 全てのノードを削除する
        /// </summary>
        /// <param name="graphView"></param>
        private static void ClearGraph(GraphView graphView)
        {
            graphView.nodes.ToList().ForEach(graphView.RemoveElement);
            graphView.edges.ToList().ForEach(graphView.RemoveElement);
        }

        /// <summary>
        /// ノードを作成する
        /// </summary>
        /// <param name="graphView"></param>
        /// <param name="graphData"></param>
        private static void CreateNodes(GraphView graphView, BTGraphDataContainer graphData)
        {
            foreach (BTNodeData nodeData in graphData.Nodes)
            {
                BTNode n = CreateBTNode(nodeData);
                if (n != null)
                {
                    graphView.AddElement(n);
                }
            }
        }

		/// <summary>
		/// 読み込んだノード情報を登録する
		/// </summary>
		/// <param name="data"></param>
		/// <returns></returns>
		private static BTNode CreateBTNode(BTNodeData data)
		{
			BTNode n = BTNodeEditorFactory.CreateNode(data.Guid, data.NodeType);
			if (n != null)
			{
				n.Guid = data.Guid;
				n.Priority = data.Priority;
				Rect rect = n.GetPosition();
				rect.position = data.Position;
				n.SetPosition(rect);
				n.FromJson(data.parameterJson);
			}
			return n;
		}

        /// <summary>
        /// Edge(Port同士を繋ぐ線)を作成
        /// </summary>
        /// <param name="graphView"></param>
        /// <param name="graphData"></param>
		private static void CreateEdges(GraphView graphView, BTGraphDataContainer graphData)
        {
            List<BTNode> nodes = GetNodes(graphView);
            foreach (BTEdgeData edgeData in graphData.Edges)
            {
                //始点のNodeと終点のNodeをGuid情報を使用し取得
                BTNode fromNode = nodes.First(x => x.Guid == edgeData.fromNodeGuid);
                BTNode toNode = nodes.First(x => x.Guid == edgeData.toNodeGuid);
                if (fromNode == null || toNode == null)
                {
                    continue;
                }

                //始点と終点のPortを取得し、Edgeをつなげる
                Port inputPort = GetT<Port>(toNode.inputContainer);
                Port outputPort = GetT<Port>(fromNode.outputContainer);
                Edge edge = ConnectPorts(inputPort, outputPort);
                graphView.Add(edge);
            }
        }

		/// <summary>
		/// VisualElementの子の中から指定したクラスを取得
		/// </summary>
		/// <typeparam name="T"></typeparam>
		/// <param name="elem"></param>
		/// <returns></returns>
		private static T GetT<T>(VisualElement elem) where T : VisualElement
        {
            foreach (VisualElement el in elem.Children())
            {
                if (el is T)
                {
                    return el as T;
                }
            }
            return null;
        }

        /// <summary>
        /// Edgeをつなげる
        /// </summary>
        /// <param name="input"></param>
        /// <param name="output"></param>
        /// <returns></returns>
        private static Edge ConnectPorts(Port input, Port output)
        {
            Edge tempEdge = new Edge() { input = input, output = output };
            tempEdge.input.Connect(tempEdge);
            tempEdge.output.Connect(tempEdge);
            return tempEdge;
        }

        private static void ApplyExpandedState(GraphView graphView, BTGraphDataContainer graphData)
        {

        }
    }

    /// <summary>
    /// ノードを生成するクラス
    /// </summary>
    public static class BTNodeEditorFactory
    {
        /// <summary>
        /// 選択されたNodeTypeに合わせてNodeを生成する
        /// </summary>
        /// <param name="guid"></param>
        /// <param name="nodeType"></param>
        /// <returns></returns>
        public static BTNode CreateNode(string guid, BTNodeType nodeType)
        {
            BTNode node = null;
            switch (nodeType)
            {
                case BTNodeType.Start:
                    node = new BTStartNode() { Guid = guid, NodeType = nodeType };
                    break;
                case BTNodeType.Move:
                    node = new BTMoveNode() { Guid = guid, NodeType = nodeType };
                    break;
                case BTNodeType.Wait:
                    node = new BTWaitNode() { Guid = guid, NodeType = nodeType };
                    break;
                case BTNodeType.Attack:
                    node = new BTAttackNode() { Guid = guid, NodeType = nodeType };
                    break;
                case BTNodeType.Random:
                    node = new BTRandomNode() { Guid = guid, NodeType = nodeType };
                    break;
                case BTNodeType.CheckDistance:
                    node = new BTCheckDistanceNode() { Guid = guid, NodeType = nodeType };
                    break;
                case BTNodeType.Selector:
                    node = new BTSelectorNode() { Guid = guid, NodeType = nodeType };
                    break;
                case BTNodeType.Sequence:
                    node = new BTSequenceNode() { Guid = guid, NodeType = nodeType };
                    break;
                case BTNodeType.DataSetString:
                    node = new BTDataSetStringNode() { Guid = guid, NodeType = nodeType };
                    break;
            }
            return node;
        }
    }
}
