using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditor.Experimental.GraphView;
using UnityEngine.UIElements;
using BT;

public class SearchMenuWindowProvider : ScriptableObject, ISearchWindowProvider
{
    private BTGraphEditor graphView;

    private EditorWindow editorWindow;

    /// <summary>
    /// 初期化
    /// </summary>
    /// <param name="graphView"></param>
    /// <param name="editorWindow"></param>
    public void Initialize(BTGraphEditor graphView, EditorWindow editorWindow)
    {
        this.graphView = graphView;
        this.editorWindow = editorWindow;
    }

    /// <summary>
    /// ノードを右クリックから作成できるようにする
    /// </summary>
    /// <param name="context"></param>
    /// <returns></returns>
    List<SearchTreeEntry> ISearchWindowProvider.CreateSearchTree(SearchWindowContext context)
    {
		List<SearchTreeEntry> entries = new List<SearchTreeEntry>();

        //右クリックをした際に表示するメニューを追加
        entries.Add(new SearchTreeGroupEntry(new GUIContent("Create Node")));
        entries.Add(new SearchTreeGroupEntry(new GUIContent("BT")) { level = 1 });

        entries.Add(new SearchTreeEntry(new GUIContent(nameof(BTStartNode))) { level = 2, userData = typeof(BTStartNode) });
        entries.Add(new SearchTreeEntry(new GUIContent(nameof(BTSelectorNode))) { level = 2, userData = typeof(BTSelectorNode) });
        entries.Add(new SearchTreeEntry(new GUIContent(nameof(BTSequenceNode))) { level = 2, userData = typeof(BTSequenceNode) });

        entries.Add(new SearchTreeGroupEntry(new GUIContent("Action")) { level = 2 });
        entries.Add(new SearchTreeEntry(new GUIContent(nameof(BTMoveNode))) { level = 3, userData = typeof(BTMoveNode) });
        entries.Add(new SearchTreeEntry(new GUIContent(nameof(BTWaitNode))) { level = 3, userData = typeof(BTWaitNode) });
        entries.Add(new SearchTreeEntry(new GUIContent(nameof(BTAttackNode))) { level = 3, userData = typeof(BTAttackNode) });

        entries.Add(new SearchTreeGroupEntry(new GUIContent("Decorator")) { level = 2 });
        entries.Add(new SearchTreeEntry(new GUIContent(nameof(BTRandomNode))) { level = 3, userData = typeof(BTRandomNode) });
        entries.Add(new SearchTreeEntry(new GUIContent(nameof(BTCheckDistanceNode))) { level = 3, userData = typeof(BTCheckDistanceNode) });

        entries.Add(new SearchTreeGroupEntry(new GUIContent("DataSet")) { level = 2 });
        entries.Add(new SearchTreeEntry(new GUIContent(nameof(BTDataSetStringNode))) { level = 3, userData = typeof(BTDataSetStringNode) });
        return entries;
    }

    bool ISearchWindowProvider.OnSelectEntry(SearchTreeEntry searchTreeEntry, SearchWindowContext context)
    {
        Type type = searchTreeEntry.userData as Type;
        Node node = Activator.CreateInstance(type) as Node;

        //マウスの位置にノードを生成
        Vector2 worldMousePos = editorWindow.rootVisualElement.ChangeCoordinatesTo(editorWindow.rootVisualElement.parent, context.screenMousePosition - editorWindow.position.position);
        Vector2 localMousePos = graphView.contentViewContainer.WorldToLocal(worldMousePos);
        node.SetPosition(new Rect(localMousePos, new Vector2(100, 100)));

        graphView.AddElement(node);
        return true;
    }
}
