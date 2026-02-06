using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEditor;
using UnityEditor.Experimental.GraphView;

public class BTGraphEditor : GraphView
{
    //ノードの接続方向
    public static readonly Orientation Orientation = Orientation.Horizontal;

    //Resourceフォルダ内の保存場所
    private const string BTPATH = "BTGraph";

    public BTGraphEditor(EditorWindow editorWindow)
    {
		//親のサイズに合わせてサイズを設定
		this.StretchToParentSize();

		//ズームできるようにする
		SetupZoom(ContentZoomer.DefaultMinScale, ContentZoomer.DefaultMaxScale);

		//背景色変更
		Insert(0, new GridBackground());

		//拡大縮小できるようにする
		this.AddManipulator(new ContentZoomer());

		//Nodeを移動できるようにする
		this.AddManipulator(new SelectionDragger());

		//画面を移動できるようにする
		this.AddManipulator(new ContentDragger());

		//範囲選択できるようにする
		this.AddManipulator(new RectangleSelector());

		SearchMenuWindowProvider menuWindowProvider = ScriptableObject.CreateInstance<SearchMenuWindowProvider>();
        menuWindowProvider.Initialize(this, editorWindow);
        nodeCreationRequest += context =>
        {
            SearchWindow.Open(new SearchWindowContext(context.screenMousePosition), menuWindowProvider);

        };
    }

	/// <summary>
	/// ノード同士の接続が正しいかチェックする
	/// </summary>
	/// <param name="startAnchor"></param>
	/// <param name="nodeAdapter"></param>
	/// <returns></returns>
	public override List<Port> GetCompatiblePorts(Port startPort, NodeAdapter nodeAdapter)
    {
		List<Port> compatibbleParts = new List<Port>();

		//接続するべきポートをフィルターする
		compatibbleParts.AddRange(ports.ToList().Where(port =>
        {
            if (startPort.node == port.node)
            {
                return false;
            }
            if (port.direction == startPort.direction)
            {
                return false;
            }
            if (port.portType != startPort.portType)
            {
                return false;
            }
            return true;
        }));

        return compatibbleParts;
    }

    /// <summary>
    /// 読み込むフォルダへのパスを取得し、BehaviourTreeを読み込む
    /// </summary>
    public void Load()
    {
		//BehaviourTreeを保存しているフォルダへのパス
		string btPath = string.Format("{0}/Resources/{1}", Application.dataPath, BTPATH);

		//ファイルを選択させ、そのファイルへのパスを取得
		string path = EditorUtility.OpenFilePanel("Select BTGraph", btPath, "asset");
        if (string.IsNullOrEmpty(path))
        {
            return;
        }
        path = path.Replace(string.Format("{0}/Resources/", Application.dataPath), "");

        string filename = System.IO.Path.GetFileNameWithoutExtension(path);
        path = string.Format("{0}/{1}", BTPATH, filename);

		//指定されたパスのファイルをロード
		BT.BTGraphSaveUtility.Load(path, this);
    }

    /// <summary>
    /// 保存するフォルダへのパスを取得し、BehaviourTreeを保存する
    /// </summary>
    public void Save()
    {
		//BehaviourTreeを保存するフォルダへのパス
		string bt_path = string.Format("{0}/Resources/{1}", Application.dataPath, BTPATH);
		string defaultFilename = string.IsNullOrWhiteSpace(bt_path) ? "bt_graph" : "";

		//保存先を選択させ、そのファイルへのパスを取得
		string path = EditorUtility.SaveFilePanel("Save BTGraph", bt_path, defaultFilename, "asset");
        if (string.IsNullOrEmpty(path))
        {
            return;
        }

        string filename = System.IO.Path.GetFileNameWithoutExtension(path);
        path = string.Format("{0}/{1}", BTPATH, filename);

		//指定されたパスのファイルに保存
		BT.BTGraphSaveUtility.Save(path, this);
    }
}
