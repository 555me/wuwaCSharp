using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class AchievementFinishView(UiViewInfo info) : UiViewBase(info)
{
	private enum EComponents
	{
		Texture,
		Desc
	}

	private AchievementData? AchievementData;

	private int Ticker = -1;

	private float CurrentRunningTime;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnBeforeShow()
	{
		int id = AchievementModel.Instance.CurrentFinishAchievementArray[0];
		AchievementModel.Instance.CurrentFinishAchievementArray.RemoveAt(0);
		AchievementData = AchievementModel.Instance.GetAchievementData(id);
		RefreshTexture();
		RefreshDesc();
		ClearTimer();
		Ticker = TickSystem.Instance.Add((Action<float>)OnTick, "Achievement", (ETickingGroup)0, true, 0, true).Id;
	}

	private void RefreshTexture()
	{
		int groupId = AchievementData.GetGroupId();
		AchievementGroupData achievementGroupData = AchievementModel.Instance.GetAchievementGroupData(groupId);
		if (!StringUtils.IsEmpty(achievementGroupData.GetTexture()))
		{
			SetTextureByPath(achievementGroupData.GetTexture(), GetTexture(0));
		}
	}

	private void RefreshDesc()
	{
		GetText(1).SetText(AchievementData.GetTitle(), true);
	}

	private void OnTick(float deltaTime)
	{
		CurrentRunningTime += deltaTime;
		if (CurrentRunningTime >= 4000f)
		{
			CloseMe();
			ClearTimer();
		}
	}

	private void ClearTimer()
	{
		CurrentRunningTime = 0f;
		if (Ticker != -1)
		{
			TickSystem.Instance.Remove(Ticker);
			Ticker = -1;
		}
	}

	protected override void OnBeforeDestroy()
	{
		ClearTimer();
	}
}
