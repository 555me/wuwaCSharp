using System;
using Aki.Config;

namespace CSharpScript.Game.Module.Activity.ActivityContent.FunPlay;

[Config(0)]
public class ActivityFunPlayConfig : ConfigBase
{
	private static ActivityFunPlayConfig? _Instance;

	public static ActivityFunPlayConfig Instance => _Instance;

	public Nullable GetFunPlayActivityChallenge(int challengeId)
	{
		return ConfigFunPlayActivityChallengeById.GetConfig(challengeId, true);
	}

	public Nullable GetFunPlaySharpComment(int commentId)
	{
		return ConfigFunPlaySharpCommentById.GetConfig(commentId, true);
	}

	public static ActivityFunPlayConfig GetOrCreateInstance()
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
		_Instance = new ActivityFunPlayConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityFunPlayConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
