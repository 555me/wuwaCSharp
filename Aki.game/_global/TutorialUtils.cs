using System;
using System.Collections.Generic;
using Aki.Config;

public class TutorialUtils : IStaticVariableResetter
{
	public static int FixedDropDropShowPlanId;

	private static Dictionary<ETutorialType, string> TutorialTypeIconMap;

	private static Dictionary<ETutorialType, string> TutorialTypeTxtMap;

	public static int? MaxLatestTutorial => ConfigCommonParamById.GetIntConfig("MaxLatestTutorial");

	static TutorialUtils()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static string AddSearchHighlight(string text)
	{
		string stringConfig = ConfigCommonParamById.GetStringConfig("TutorialSearchColor");
		return $"<color={stringConfig.ToLower()}>{text}</color>";
	}

	public static void CreateStaticDefaultValue()
	{
		TutorialTypeTxtMap = new Dictionary<ETutorialType, string>
		{
			{
				ETutorialType.All,
				"GuideTutorialType_0"
			},
			{
				ETutorialType.QteReaction,
				"GuideTutorialType_1"
			},
			{
				ETutorialType.Enemy,
				"GuideTutorialType_2"
			},
			{
				ETutorialType.System,
				"GuideTutorialType_3"
			},
			{
				ETutorialType.Adventure,
				"GuideTutorialType_4"
			},
			{
				ETutorialType.BuffOnEnemy,
				"GuideTutorialType_5"
			}
		};
		TutorialTypeIconMap = new Dictionary<ETutorialType, string>
		{
			{
				ETutorialType.All,
				"SP_TutorialIconAll"
			},
			{
				ETutorialType.QteReaction,
				"SP_TutorialIconQteReaction"
			},
			{
				ETutorialType.Enemy,
				"SP_TutorialIconEnemy"
			},
			{
				ETutorialType.System,
				"SP_TutorialIconSystem"
			},
			{
				ETutorialType.Adventure,
				"SP_TutorialIconAdventure"
			},
			{
				ETutorialType.BuffOnEnemy,
				"SP_TutorialIconBuff"
			}
		};
		FixedDropDropShowPlanId = 1;
	}

	public static void ResetStaticDefaultValue()
	{
		TutorialTypeTxtMap = null;
		TutorialTypeIconMap = null;
		FixedDropDropShowPlanId = 0;
	}

	public static string? GetTutorialTypeIconPath(ETutorialType type)
	{
		if (TutorialTypeIconMap.ContainsKey(type))
		{
			string resourceId = TutorialTypeIconMap[type];
			return UiResourceConfig.Instance.GetResourcePath(resourceId);
		}
		return null;
	}

	public static string? GetTutorialTypeTxt(ETutorialType type)
	{
		if (TutorialTypeTxtMap.ContainsKey(type))
		{
			return TutorialTypeTxtMap[type];
		}
		return null;
	}
}
