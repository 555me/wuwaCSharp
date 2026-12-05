using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class AchievementCompleteTipsView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	private enum EComponent
	{
		AchievementIcon,
		AchievementName,
		LayoutRoot,
		AchievementStarObj
	}

	private readonly float TimeToClose = 4000f;

	private readonly float TimeLessClose = 1500f;

	private GenericLayout<AchievementCompleteTipsStarItem, bool>? StarLayout;

	private float CloseTimerDown;

	private bool IsShowFirst = true;

	private bool HaveClosed;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIText)),
			(2, typeof(UUIHorizontalLayout)),
			(3, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		if (OpenParam is AchievementData achievementData)
		{
			StarLayout = new GenericLayout<AchievementCompleteTipsStarItem, bool>((UUILayoutBase)(object)GetHorizontalLayout(2), CreateStarItem);
			int groupId = achievementData.GetGroupId();
			AchievementGroupData achievementGroupData = AchievementModel.Instance.GetAchievementGroupData(groupId);
			if (!StringUtils.IsEmpty(achievementGroupData.GetTexture()))
			{
				SetTextureByPath(achievementGroupData.GetTexture(), GetTexture(0));
			}
			GetText(1).SetText(achievementData.GetTitle(), true);
			RefreshStarLayout(achievementData);
		}
	}

	protected override void OnBeforeShow()
	{
		if (CloseTimerDown < TimeLessClose && !IsShowFirst)
		{
			CloseTimerDown = 0f;
			UiViewSequence.PlaySequence("Start");
		}
		IsShowFirst = false;
	}

	protected override void OnTick(float delta)
	{
		if (!HaveClosed)
		{
			CloseTimerDown += delta;
			if (CloseTimerDown >= TimeToClose)
			{
				HaveClosed = true;
				CloseMe();
			}
		}
	}

	private void RefreshStarLayout(AchievementData achievementData)
	{
		List<bool> list = new List<bool>();
		int maxStar = achievementData.GetMaxStar();
		int achievementConfigStar = achievementData.GetAchievementConfigStar();
		for (int i = 0; i < maxStar; i++)
		{
			bool item = achievementConfigStar > i;
			list.Add(item);
		}
		StarLayout.RefreshByData(list);
	}

	private AchievementCompleteTipsStarItem CreateStarItem()
	{
		return new AchievementCompleteTipsStarItem();
	}
}
