using System;
using System.Collections.Generic;

namespace CSharpScript.Game.LevelGamePlay.NpcSequencePerform;

[Model(0)]
public class NpcSequencePerformModel : ModelBase
{
	public readonly Dictionary<string, NpcSequencePerformInstance> KeyToInstance = new Dictionary<string, NpcSequencePerformInstance>();

	public readonly Dictionary<int, NpcSequencePerformInstance> ActorToInstance = new Dictionary<int, NpcSequencePerformInstance>();

	public readonly Dictionary<int, NpcSequencePerformInstance> PlayerToInstance = new Dictionary<int, NpcSequencePerformInstance>();

	private int GenerationSeed;

	private int RequestIdSeed;

	private static NpcSequencePerformModel? _Instance;

	public static NpcSequencePerformModel Instance => _Instance;

	protected override bool OnClear()
	{
		ClearIndexes();
		return true;
	}

	protected override bool OnLeaveLevel()
	{
		ClearIndexes();
		return true;
	}

	public int CreateGeneration()
	{
		GenerationSeed++;
		return GenerationSeed;
	}

	public int CreateRequestId()
	{
		RequestIdSeed++;
		return RequestIdSeed;
	}

	public NpcSequencePerformInstance? GetInstanceByKey(string key)
	{
		if (!KeyToInstance.TryGetValue(key, out NpcSequencePerformInstance value))
		{
			return null;
		}
		return value;
	}

	public NpcSequencePerformInstance? GetInstanceByActor(int pbDataId)
	{
		if (!ActorToInstance.TryGetValue(pbDataId, out NpcSequencePerformInstance value))
		{
			return null;
		}
		return value;
	}

	public NpcSequencePerformInstance? GetInstanceByPlayer(int playerObjectIndex)
	{
		if (!PlayerToInstance.TryGetValue(playerObjectIndex, out NpcSequencePerformInstance value))
		{
			return null;
		}
		return value;
	}

	private void ClearIndexes()
	{
		KeyToInstance.Clear();
		ActorToInstance.Clear();
		PlayerToInstance.Clear();
	}

	public static NpcSequencePerformModel GetOrCreateInstance()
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
		_Instance = new NpcSequencePerformModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static NpcSequencePerformModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
