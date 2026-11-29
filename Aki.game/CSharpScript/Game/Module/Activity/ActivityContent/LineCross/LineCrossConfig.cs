using System;
using Aki.Config;

namespace CSharpScript.Game.Module.Activity.ActivityContent.LineCross;

[Config(0)]
public class LineCrossConfig : ConfigBase
{
	private static LineCrossConfig? _Instance;

	public static LineCrossConfig Instance => _Instance;

	public Nullable GetLineCrossEntranceById(int id)
	{
		return ConfigLineCrossEntranceById.GetConfig(id, true);
	}

	public Nullable GetLineCrossGroupByGroupId(int groupId)
	{
		return ConfigLineCrossGroupByGroupId.GetConfig(groupId, true);
	}

	public Nullable GetLineCrossChallengeById(int id)
	{
		return ConfigLineCrossChallengeById.GetConfig(id, true);
	}

	public Nullable GetLineCrossActivityById(int id)
	{
		return ConfigLineCrossActivityByActivityId.GetConfig(id, true);
	}

	public static LineCrossConfig GetOrCreateInstance()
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
		_Instance = new LineCrossConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static LineCrossConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
