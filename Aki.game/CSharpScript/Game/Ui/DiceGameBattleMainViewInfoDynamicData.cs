using System;
using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.Ui;

internal sealed class DiceGameBattleMainViewInfoDynamicData : ViewInfoDynamicData, IViewInfoDynamicSceneData
{
	private const int LuxurySceneType = 1;

	private const string NormalSceneId = "UI_UIMap_Dicegame";

	private const string LuxurySceneId = "UI_UIMap_Dicegame_01";

	public string GetSceneId()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		int num = DiceGameEntryState.Current?.DungeonGroupId ?? 0;
		if (num <= 0)
		{
			return "UI_UIMap_Dicegame";
		}
		Nullable dungeonGroup = DiceGameConfig.Instance.GetDungeonGroup(num);
		if (dungeonGroup.HasValue)
		{
			DiceGameDungeonGroup valueOrDefault = dungeonGroup.GetValueOrDefault();
			if (valueOrDefault.SceneType == 1)
			{
				return "UI_UIMap_Dicegame_01";
			}
		}
		return "UI_UIMap_Dicegame";
	}

	internal static ULevel? GetLoadedSceneLevel(UWorld world)
	{
		UKuroUiSceneSystem kuroUiSceneSystem = UKuroUiSceneSystem.GetKuroUiSceneSystem(world);
		UKuroUiSceneInfo obj = ((kuroUiSceneSystem != null) ? kuroUiSceneSystem.AllStreamingLevelInfo.Get(UiSceneManager.Instance.GlobalGiMainScene) : null);
		if (obj == null)
		{
			return null;
		}
		ULevelStreamingDynamic levelStreaming = obj.LevelStreaming;
		if (levelStreaming == null)
		{
			return null;
		}
		return ((ULevelStreaming)levelStreaming).GetLoadedLevel();
	}
}
