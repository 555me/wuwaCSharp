using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Activity.ActivityContent.SpringManor;
using CSharpScript.Game.Module.MapRogue;
using CSharpScript.Game.Module.Roguelike;
using CSharpScript.Game.Ui;

public class RouletteFunctionOpenController : IStaticVariableResetter
{
	private static Dictionary<ERouletteFuncId, Action>? RouletteFunctionOpenMap;

	static RouletteFunctionOpenController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void OpenRelateView(ERouletteFuncId rouletteFuncId)
	{
		if (RouletteFunctionOpenMap.TryGetValue(rouletteFuncId, out Action value))
		{
			value();
		}
		else
		{
			Log.Instance.Error((ELogModule)50, (ELogAuthor)38, "[FunctionRoulette] 查找不到对应FuncId打开界面的实现方式,请在RouletteFunctionOpenController中注册", new ReadOnlySpan<(string, object)>(("功能ID", (object)rouletteFuncId)));
		}
	}

	private static void OpenWeeklyRogueInfoView()
	{
		if (WeeklyRogueModel.Instance.CheckIsInWeeklyRogue())
		{
			UiManager.Instance.OpenView(EUiViewName.WeeklyRogueInfo);
		}
	}

	private static void OpenRogueResSummaryView()
	{
		if (MapRogueController.Instance.CheckInMapRogueInstance())
		{
			UiManager.Instance.OpenView(EUiViewName.RogueBattleSummary);
		}
	}

	private static void OpenSurvivorsInfoView()
	{
		if (SurvivorsRogueController.Instance.CheckInSurvivorsRogueInstance())
		{
			UiManager.Instance.OpenView(EUiViewName.SurvivorsTabMainView);
		}
	}

	private static void OpenHonamiStoryQuestView()
	{
		if (HonamiStoryUtil.CheckInHonamiStoryAreaDungeon())
		{
			UiManager.Instance.OpenView(EUiViewName.HonamiStoryQuestView);
		}
	}

	private static void OpenSpringManorAtmosphereView()
	{
		if (SpringManorModel.Instance.CheckInInstance())
		{
			UiManager.Instance.OpenView(EUiViewName.SpringManorAtmosphereLevelView);
		}
	}

	private static void OpenSpringManorQuestView()
	{
		if (SpringManorModel.Instance.CheckInInstance())
		{
			UiManager.Instance.OpenView(EUiViewName.SpringManorQuestView);
		}
	}

	private static void OpenSpringManorRoleSwitchView()
	{
		if (SpringManorModel.Instance.CheckInInstance())
		{
			UiManager.Instance.OpenView(EUiViewName.SpringManorRoleSwitchView);
		}
	}

	private static void OpenRoguelikeInfoView()
	{
		if (RoguelikeModel.Instance.CheckInRoguelike())
		{
			RoguelikeController.Instance.OpenRogueInfoView();
		}
	}

	public static void CreateStaticDefaultValue()
	{
		RouletteFunctionOpenMap = new Dictionary<ERouletteFuncId, Action>
		{
			{
				ERouletteFuncId.WeeklyRogueInfo,
				OpenWeeklyRogueInfoView
			},
			{
				ERouletteFuncId.RogueResBattleSummaryInfo,
				OpenRogueResSummaryView
			},
			{
				ERouletteFuncId.SurvivorsInfo,
				OpenSurvivorsInfoView
			},
			{
				ERouletteFuncId.HonamiStoryQuest,
				OpenHonamiStoryQuestView
			},
			{
				ERouletteFuncId.SpringManorAtmosphere,
				OpenSpringManorAtmosphereView
			},
			{
				ERouletteFuncId.SpringManorQuest,
				OpenSpringManorQuestView
			},
			{
				ERouletteFuncId.SpringManorRoleSwitch,
				OpenSpringManorRoleSwitchView
			},
			{
				ERouletteFuncId.RoguelikeInfo,
				OpenRoguelikeInfoView
			}
		};
	}

	public static void ResetStaticDefaultValue()
	{
		RouletteFunctionOpenMap = null;
	}
}
