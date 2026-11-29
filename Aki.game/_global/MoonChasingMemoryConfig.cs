using System;
using System.Collections.Generic;
using Aki.Config;

[Config(0)]
public class MoonChasingMemoryConfig : ConfigBase
{
	private static MoonChasingMemoryConfig? _Instance;

	public static MoonChasingMemoryConfig Instance => _Instance;

	public IReadOnlyList<TrackMoonMemory> GetMemoryByClassify(int classify)
	{
		return ConfigTrackMoonMemoryByClassify.GetConfigList(classify, true) ?? new List<TrackMoonMemory>();
	}

	public Nullable GetMemoryById(int id)
	{
		return ConfigTrackMoonMemoryById.GetConfig(id, true);
	}

	public IReadOnlyList<TrackMoonMemory> GetAllMemoryInfo()
	{
		return ConfigTrackMoonMemoryAll.GetConfigList(true) ?? new List<TrackMoonMemory>();
	}

	public static MoonChasingMemoryConfig GetOrCreateInstance()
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
		_Instance = new MoonChasingMemoryConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MoonChasingMemoryConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
