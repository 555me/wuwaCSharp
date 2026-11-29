using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.Plot;

public class MusicSubtitleConfig : ConfigBase
{
	private static MusicSubtitleConfig? _Instance;

	public static MusicSubtitleConfig Instance => _Instance;

	protected override bool OnInit()
	{
		return true;
	}

	protected override bool OnClear()
	{
		return true;
	}

	public IReadOnlyList<MusicSubTitle>? GetMusicSubtitle(string id)
	{
		return ConfigMusicSubTitleBySubtitleGroupTag.GetConfigList(id, true);
	}

	public static MusicSubtitleConfig GetOrCreateInstance()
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
		_Instance = new MusicSubtitleConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MusicSubtitleConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
