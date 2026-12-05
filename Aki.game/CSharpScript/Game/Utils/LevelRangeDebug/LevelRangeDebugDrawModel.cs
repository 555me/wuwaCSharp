using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Utils.LevelRangeDebug;

[Model(0)]
public class LevelRangeDebugDrawModel : ModelBase
{
	public Dictionary<ELevelRangeType, LevelRangeDrawData>? DrawDataMap;

	public EDebugDrawMode DrawMode;

	public float DrawRemainTime;

	public Dictionary<int, LevelRangeTreeReferenceData>? QuestReferenceDataMap;

	public Dictionary<int, LevelRangeTreeReferenceData>? LevelPlayReferenceDataMap;

	public Queue<LevelRangeDrawVolumeCache>? DrawVolumeCache;

	private static LevelRangeDebugDrawModel? _Instance;

	public static LevelRangeDebugDrawModel Instance => _Instance;

	public static LevelRangeDebugDrawModel GetOrCreateInstance()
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
		_Instance = new LevelRangeDebugDrawModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static LevelRangeDebugDrawModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
