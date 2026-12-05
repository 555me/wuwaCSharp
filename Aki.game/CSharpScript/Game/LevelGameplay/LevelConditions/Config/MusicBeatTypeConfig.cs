using System;
using Aki.Config;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions.Config;

[Config(0)]
public class MusicBeatTypeConfig : ConfigBase
{
	private static MusicBeatTypeConfig? _Instance;

	public static MusicBeatTypeConfig Instance => _Instance;

	public Nullable GetMusicBeatTypeConfig(string beatType)
	{
		return ConfigMusicBeatTypeByBeatType.GetConfig(beatType, true);
	}

	public static MusicBeatTypeConfig GetOrCreateInstance()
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
		_Instance = new MusicBeatTypeConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MusicBeatTypeConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
