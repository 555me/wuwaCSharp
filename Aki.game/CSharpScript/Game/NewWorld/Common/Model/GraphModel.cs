using System;
using System.Collections.Generic;
using CSharpScript.Game.NewWorld.SceneItem.Interface;

namespace CSharpScript.Game.NewWorld.Common.Model;

[Model(0)]
public class GraphModel : ModelBase
{
	public Dictionary<int, ISceneItemGraph>? SceneItemGraphs;

	private static GraphModel? _Instance;

	public static GraphModel Instance => _Instance;

	protected override bool OnInit()
	{
		SceneItemGraphs = new Dictionary<int, ISceneItemGraph>();
		return true;
	}

	protected override bool OnClear()
	{
		SceneItemGraphs?.Clear();
		SceneItemGraphs = null;
		return true;
	}

	public static GraphModel GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new GraphModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static GraphModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
