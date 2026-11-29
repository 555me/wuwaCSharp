using System;

namespace CSharpScript.Game.Module.Roguelike;

public class RoguelikeAchieveDefine : IStaticVariableResetter
{
	public const int ROGUELIKE_ACHIEVE_TOKEN_PANEL_MORE_THRESHOLD = 8;

	private static string? RoguelikeAchieveSavedStateIconPathInternal;

	private static string? RoguelikeAchieveUnSavedStateIconPathInternal;

	public static string RoguelikeAchieveSavedStateIconPath
	{
		get
		{
			if (RoguelikeAchieveSavedStateIconPathInternal == null)
			{
				RoguelikeAchieveSavedStateIconPathInternal = UiResourceConfig.Instance.GetResourcePath("SP_RoguelikeSavedFileRecordIcon");
			}
			return RoguelikeAchieveSavedStateIconPathInternal;
		}
	}

	public static string RoguelikeAchieveUnSavedStateIconPath
	{
		get
		{
			if (RoguelikeAchieveUnSavedStateIconPathInternal == null)
			{
				RoguelikeAchieveUnSavedStateIconPathInternal = UiResourceConfig.Instance.GetResourcePath("SP_RoguelikeUnSavedFileRecordIcon");
			}
			return RoguelikeAchieveUnSavedStateIconPathInternal;
		}
	}

	static RoguelikeAchieveDefine()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		RoguelikeAchieveSavedStateIconPathInternal = null;
		RoguelikeAchieveUnSavedStateIconPathInternal = null;
	}

	public static void ResetStaticDefaultValue()
	{
		RoguelikeAchieveSavedStateIconPathInternal = null;
		RoguelikeAchieveUnSavedStateIconPathInternal = null;
	}
}
