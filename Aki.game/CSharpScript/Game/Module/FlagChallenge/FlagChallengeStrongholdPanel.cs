using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.FlagChallenge;

public class FlagChallengeStrongholdPanel : UiPanelBase
{
	private readonly int ActivityId;

	private readonly int StrongholdId;

	public FlagChallengeStrongholdPanel(int activityId, int strongholdId)
	{
		ActivityId = activityId;
		StrongholdId = strongholdId;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIArtText)),
			(2, typeof(UUITexture)),
			(3, typeof(UUISprite))
		};
	}

	protected override void OnStart()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		FlagChallengeStrongholdData strongholdData = FlagChallengeModel.Instance.GetFlagChallengeData(ActivityId).GetStrongholdData(StrongholdId);
		FlagStronghold strongholdConfig = strongholdData.StrongholdConfig;
		int monsterLevel = strongholdConfig.MonsterLevel;
		GetArtText(1).SetText(monsterLevel.ToString());
		SetTextureByPath(strongholdConfig.MonsterIconPath, GetTexture(2));
		((UUIItem)GetSprite(3)).SetUIActive(strongholdData.IsPass);
		switch (FlagChallengeModel.Instance.GetLevelDiffType(ActivityId, monsterLevel))
		{
		case EFlagChallengeLevelDiffType.Easy:
			SetDiffIcon("T_EnemyFlagChallengeLevelGreenBg");
			break;
		case EFlagChallengeLevelDiffType.Normal:
			SetDiffIcon("T_EnemyFlagChallengeLevelYellowBg");
			break;
		case EFlagChallengeLevelDiffType.Hard:
			SetDiffIcon("T_EnemyFlagChallengeLevelRedBg");
			break;
		}
	}

	private void SetDiffIcon(string resId)
	{
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(resId);
		SetTextureByPath(resourcePath, GetTexture(0));
	}
}
