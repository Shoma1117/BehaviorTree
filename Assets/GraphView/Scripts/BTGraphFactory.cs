using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace BT
{
    /// <summary>
    /// 読み込んだ情報をもとに、Nodeを生成するクラス
    /// </summary>
    public static class BTGraphFactory
    {
        /// <summary>
        /// データコンテナを渡して読み込み
        /// </summary>
        /// <param name="containerObject"></param>
        /// <returns></returns>
		public static BTGraph Load(BTGraphDataContainer containerObject)
		{
            //BT生成
			BTGraph graph = new BTGraph();
			CreateNodes(graph, containerObject);

			return graph;
		}
		
        /// <summary>
        /// ファイル名で読み込み
        /// </summary>
        /// <param name="filename"></param>
        /// <returns></returns>
        public static BTGraph Load(string filename)
        {
            //ファイル名で検索して読み込み
			BTGraphDataContainer graphData = Resources.Load<BTGraphDataContainer>(filename);
            if (graphData == null)
            {
                return null;
            }

            //BT生成
			BTGraph graph = new BTGraph();
            CreateNodes(graph, graphData);

            return graph;
        }

        /// <summary>
        /// BTBaseのリストにノードを追加し、初期化する
        /// </summary>
        /// <param name="graph"></param>
        /// <param name="graphData"></param>
		private static void CreateNodes(BTGraph graph, BTGraphDataContainer graphData)
		{
			List<BTBase> list = new List<BTBase>();
			foreach (var nodeData in graphData.Nodes)
			{
				list.Add(CreateBTNode(nodeData));
			}
			CalculateConnection(list, graphData);
			graph.Init(list);
		}

		/// <summary>
		/// ノードを生成し、データを反映させる
		/// </summary>
		/// <param name="data"></param>
		/// <returns></returns>
		private static BTBase CreateBTNode(BTNodeData data)
		{
			BTBase n = CreateNode(data.NodeType);
			n.Data = data;
			n.FromJson(data.parameterJson);
			return n;
		}

        /// <summary>
        /// nodeTypeに応じたノードを生成する
        /// </summary>
        /// <param name="nodeType"></param>
        /// <returns></returns>
		private static BTBase CreateNode(BTNodeType nodeType)
        {
            BTBase node = null;
            switch (nodeType)
            {
                case BTNodeType.Start:
                    node = new BTStart();
                    break;
                case BTNodeType.Move:
                    node = new BTMove();
                    break;
                case BTNodeType.Wait:
                    node = new BTWait();
                    break;
                case BTNodeType.Attack:
                    node = new BTAttack();
                    break;
                case BTNodeType.Random:
                    node = new BTRandom();
                    break;
                case BTNodeType.CheckDistance:
                    node = new BTCheckDistance();
                    break;
                case BTNodeType.Selector:
                    node = new BTSelector();
                    break;
                case BTNodeType.Sequence:
                    node = new BTSequence();
                    break;
                case BTNodeType.DataSetString:
                    node = new BTDataSetString();
                    break;
            }
            return node;
        }

        /// <summary>
        /// 始点のノードと終点のノードを取得し、繋げる
        /// </summary>
        /// <param name="nodes"></param>
        /// <param name="graphData"></param>
        private static void CalculateConnection(List<BTBase> nodes, BTGraphDataContainer graphData)
        {
            foreach (var edgeData in graphData.Edges)
            {
                BTBase fromNode = nodes.First(x => x.Data.Guid == edgeData.fromNodeGuid);
                BTBase toNode = nodes.First(x => x.Data.Guid == edgeData.toNodeGuid);
                if (fromNode == null || toNode == null)
                {
                    continue;
                }

                fromNode.ConnectionNodeList.Add(toNode);
            }
        }
    }
}
