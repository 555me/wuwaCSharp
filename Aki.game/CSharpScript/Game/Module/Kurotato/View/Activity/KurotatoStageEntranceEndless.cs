using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Kurotato.Data;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Kurotato.View.Activity;

public class KurotatoStageEntranceEndless : UiPanelBase
{
	private enum EStageEntranceEndlessComponents
	{
		BtnSelf,
		TextureScore,
		TextLevelName,
		RedDot
	}

	public EKurotatoLevelMode LevelMode = EKurotatoLevelMode.Endless;

	public Action? ClickCallback;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnSelfBtnClick));
		BtnBindInfo = list2;
	}

	public void InitView(EKurotatoLevelMode levelMode)
	{
		LevelMode = levelMode;
		RefreshView();
	}

	public void RefreshView()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		KurotatoLevelGroup value = KurotatoConfig.Instance.GetLevelGroupConfig((int)LevelMode).Value;
		LguiUtil.Instance.SetLocalTextNew(GetText(2), value.Name);
		KurotatoActivityData? activityData = KurotatoActivityController.Instance.GetActivityData();
		int currentEndlessModeWave = activityData.GetCurrentEndlessModeWave();
		string currentScoreLevelIcon = activityData.GetCurrentScoreLevelIcon(currentEndlessModeWave);
		UUITexture texture = GetTexture(1);
		bool flag = !string.IsNullOrEmpty(currentScoreLevelIcon);
		((UUIItem)texture).SetUIActive(flag);
		if (flag)
		{
			SetTextureByPath(currentScoreLevelIcon, texture);
		}
		bool uIActive = activityData.IsStageEntranceRedDot(LevelMode);
		GetItem(3).SetUIActive(uIActive);
	}

	private void OnSelfBtnClick()
	{
		ClickCallback?.Invoke();
	}
}
