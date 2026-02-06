using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEngine.UIElements;

public class BTGraphEditorWindow : EditorWindow
{
	/// <summary>
	/// メニュー項目を追加し、ウィンドウを開けるようにする
	/// </summary>
	[MenuItem("Window/BehaviourTreeGraphEditor")]
    public static void Open()
    {
        GetWindow<BTGraphEditorWindow>(ObjectNames.NicifyVariableName(nameof(BTGraphEditorWindow)));
    }

    private void OnEnable()
    {
		BTGraphEditor graphViewEditor = new BTGraphEditor(this);
        rootVisualElement.Add(graphViewEditor);

        //スタイルを決める
		VisualElement horizontal = new VisualElement();
        StyleEnum<FlexDirection> fd = horizontal.style.flexDirection;
        fd.value = FlexDirection.Row;
        horizontal.style.flexDirection = fd;

		//LoadボタンとSaveボタンを作る
		horizontal.Add(new Button(graphViewEditor.Load) { text = "Load" });
        horizontal.Add(new Button(graphViewEditor.Save) { text = "Save" });

        rootVisualElement.Add(horizontal);
    }
}
