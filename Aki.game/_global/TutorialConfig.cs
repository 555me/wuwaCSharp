using System;
using Aki.Config;

[Config(0)]
public class TutorialConfig : ConfigBase
{
	private static TutorialConfig? _Instance;

	public static TutorialConfig Instance => _Instance;

	public Nullable GetTutorial(int tutorialId)
	{
		return ConfigGuideTutorialById.GetConfig(tutorialId, true);
	}

	public bool HasUnlockReward(int tutorialId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable tutorial = GetTutorial(tutorialId);
		if (!tutorial.HasValue)
		{
			return false;
		}
		GuideTutorial valueOrDefault = tutorial.GetValueOrDefault();
		return !valueOrDefault.DisableDropReward;
	}

	public static TutorialConfig GetOrCreateInstance()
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
		_Instance = new TutorialConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static TutorialConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
