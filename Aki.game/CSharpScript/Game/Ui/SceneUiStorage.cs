using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Ui;

public class SceneUiStorage : Singleton
{
	private readonly Dictionary<string, SceneUiInfo> SceneUiInfoMap = new Dictionary<string, SceneUiInfo>();

	private static SceneUiStorage? _instance;

	public static SceneUiStorage Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new SceneUiStorage();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public SceneUiInfo? Get(string viewName)
	{
		return SceneUiInfoMap.GetValueOrDefault(viewName);
	}

	public void Register((string ViewName, Func<SceneUiView> CreateView, string ResourceId)[] sceneUiInfoList)
	{
		for (int i = 0; i < sceneUiInfoList.Length; i++)
		{
			(string, Func<SceneUiView>, string) tuple = sceneUiInfoList[i];
			var (text, _, _) = tuple;
			if (SceneUiInfoMap.ContainsKey(text))
			{
				Log.Instance.Error((ELogModule)164, (ELogAuthor)75, "[SceneUiStorage]重复注册", new ReadOnlySpan<(string, object)>(("ViewName", (object)text)));
				continue;
			}
			SceneUiInfoMap[text] = new SceneUiInfo
			{
				CreateView = tuple.Item2,
				ResourceId = tuple.Item3
			};
		}
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		SceneUiStorage? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static SceneUiStorage()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
