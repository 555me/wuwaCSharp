using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.BossRush;

internal class BossRushRewardTabItem : GridProxyAbstract<BossRushTaskTab>
{
	public class EBossRushRewardTabItemComponent
	{
		public const int Toggle = 0;

		public const int Text = 1;

		public const int Texture = 2;

		public const int RedDotItem = 3;
	}

	private BossRushTaskTab Tab;

	public Action<BossRushRewardTabItem> ClickCallBack;

	public void SetClickCallBack(Action<BossRushRewardTabItem> callback)
	{
		ClickCallBack = callback;
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnClickToggle));
		BtnBindInfo = list2;
	}

	public override void Refresh(BossRushTaskTab data, bool isSelected, int gridIndex)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		Tab = data;
		if (gridIndex == 0)
		{
			ClickCallBack?.Invoke(this);
			GetExtendToggle(0).SetToggleState((EToggleState)1, false, false, false);
		}
		else
		{
			SetToggleUnCheck();
		}
		BossRushTaskTab val = data;
		LguiUtil.Instance.SetLocalTextNew(GetText(1), val.TabTitle);
		SetTextureByPath(val.Texture, GetTexture(2));
		RefreshRedDot();
	}

	public void RefreshRedDot()
	{
		bool tabRedDotState = (ActivityModel.Instance.GetActivityById(Tab.ActivityId) as BossRushData).GetTabRedDotState(Tab.TabId);
		SetRedDotActive(tabRedDotState);
	}

	private void OnClickToggle(EToggleState state)
	{
		ClickCallBack?.Invoke(this);
	}

	public void SetToggleUnCheck()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)0, false, false, false);
	}

	public BossRushTaskTab GetTab()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return Tab;
	}

	public void SetRedDotActive(bool isShow)
	{
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(isShow);
		}
	}
}
