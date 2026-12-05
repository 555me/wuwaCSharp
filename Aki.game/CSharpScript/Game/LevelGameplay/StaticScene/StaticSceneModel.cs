using System;

namespace CSharpScript.Game.LevelGamePlay.StaticScene;

public class StaticSceneModel : ModelBase
{
	public bool IsNotAutoExitSceneCamera;

	public bool IsForceKeepUi;

	private static StaticSceneModel? _Instance;

	public static StaticSceneModel Instance => _Instance;

	protected override bool OnInit()
	{
		return true;
	}

	protected override bool OnClear()
	{
		IsNotAutoExitSceneCamera = false;
		IsForceKeepUi = false;
		return true;
	}

	public static StaticSceneModel GetOrCreateInstance()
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
		_Instance = new StaticSceneModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static StaticSceneModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
