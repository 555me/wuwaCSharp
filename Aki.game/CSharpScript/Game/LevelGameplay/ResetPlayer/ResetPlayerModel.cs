using System;
using System.Collections.Generic;

namespace CSharpScript.Game.LevelGamePlay.ResetPlayer;

public class ResetPlayerModel : ModelBase
{
	public bool IsReseting;

	public HashSet<int> CueHandleSet = new HashSet<int>();

	public EntityHandle? DisableMoveEntityHandle;

	private static ResetPlayerModel? _Instance;

	public static ResetPlayerModel Instance => _Instance;

	public static ResetPlayerModel GetOrCreateInstance()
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
		_Instance = new ResetPlayerModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ResetPlayerModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
