using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Views.Backpack;

public class DangoBrawlShopStateTips : UiViewBase
{
	private enum EComponent
	{
		PnlMale,
		PnlFemale,
		TxtRoundNum
	}

	public DangoBrawlShopStateTips(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnBeforeShow()
	{
		RefreshGenderPanel();
		RefreshRoundNum();
	}

	protected override void OnAfterShow()
	{
		CloseMe();
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Emit(EEventName.OnDangoBrawlShopStateTipsClosed);
	}

	private void RefreshGenderPanel()
	{
		bool flag = PlayerInfoModel.Instance.GetPlayerGender() == EPlayerGender.Male;
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		UUIItem? item2 = GetItem(1);
		if (item2 != null)
		{
			item2.SetUIActive(!flag);
		}
	}

	private void RefreshRoundNum()
	{
		int num = ActivityDangoBrawlController.Instance.MyActivityData?.GetShopRound() ?? 0;
		LguiUtil.Instance.SetLocalTextNew(GetText(2), "DangoBrawlBattleUIText_026", new _003C_003Ez__ReadOnlySingleElementList<object>(num));
	}
}
