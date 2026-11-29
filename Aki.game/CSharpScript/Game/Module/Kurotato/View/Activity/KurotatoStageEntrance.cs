using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Kurotato.Data;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Kurotato.View.Activity;

public class KurotatoStageEntrance : UiPanelBase
{
	private enum EStageEntranceComponents
	{
		BtnSelf,
		PanelNormal,
		PanelFinish,
		TextLevelNum,
		TextLevelTotalNum,
		TextLevelName,
		SpriteFinish,
		RedDot
	}

	public EKurotatoLevelMode LevelMode = EKurotatoLevelMode.Teach;

	public Action? ClickCallback;

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUISprite));
		num2++;
		span[num2] = (7, typeof(UUIItem));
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
		LguiUtil.Instance.SetLocalTextNew(GetText(5), value.Name);
		KurotatoActivityData? activityData = KurotatoActivityController.Instance.GetActivityData();
		var (num, num2) = activityData.GetLevelProgressByLevelGroup((int)LevelMode);
		GetText(3).SetText(num.ToString(), true);
		GetText(4).SetText("/" + num2, true);
		GetItem(1).SetUIActive(num < num2);
		GetItem(2).SetUIActive(num >= num2);
		((UUIItem)GetSprite(6)).SetUIActive(num >= num2);
		bool uIActive = activityData.IsStageEntranceRedDot(LevelMode);
		GetItem(7).SetUIActive(uIActive);
	}

	private void OnSelfBtnClick()
	{
		ClickCallback?.Invoke();
	}
}
