using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.FlagChallenge;

public class FlagChallengeLevelInfoItem : UiPanelBase
{
	private readonly int ActivityId;

	public FlagChallengeLevelInfoItem(int activityId)
	{
		ActivityId = activityId;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIArtText)),
			(1, typeof(UUIText)),
			(2, typeof(UUISprite)),
			(3, typeof(UUIButtonComponent)),
			(4, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (3, new Action(OnHelpBtnClick)) };
	}

	protected override void OnStart()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		int roleLevelHelpId = FlagChallengeConfig.Instance.GetRoleLevelHelpId();
		((ULGUIBehaviour)GetButton(3)).RootUIComp.Get().SetUIActive(roleLevelHelpId > 0);
	}

	public void RefreshView()
	{
		FlagChallengeModel instance = FlagChallengeModel.Instance;
		int totalLevel = instance.GetTotalLevel(ActivityId);
		int totalLevelExp = instance.GetTotalLevelExp(ActivityId);
		GetArtText(0).SetText(totalLevel.ToString());
		int targetLevelExp = instance.GetTargetLevelExp(ActivityId, totalLevel, totalLevelExp);
		int targetLevelUpExp = instance.GetTargetLevelUpExp(ActivityId, totalLevel);
		string text = $"{targetLevelExp}/{targetLevelUpExp}";
		UUIText? text2 = GetText(1);
		if (text2 != null)
		{
			text2.SetText(text, true);
		}
		float targetLevelExpProgress = instance.GetTargetLevelExpProgress(ActivityId, totalLevel, totalLevelExp);
		UUISprite? sprite = GetSprite(2);
		if (sprite != null)
		{
			sprite.SetFillAmount(targetLevelExpProgress);
		}
		GetText(4).ShowTextNew("Morale_32_Main_Lv");
	}

	private void OnHelpBtnClick()
	{
		int roleLevelHelpId = FlagChallengeConfig.Instance.GetRoleLevelHelpId();
		HelpController.Instance.OpenHelpById(roleLevelHelpId);
	}
}
