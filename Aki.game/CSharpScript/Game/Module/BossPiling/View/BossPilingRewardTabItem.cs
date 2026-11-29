using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.BossPiling.View;

public class BossPilingRewardTabItem : GridProxyAbstract<int>
{
	private enum ETab
	{
		Toggle,
		Text,
		Texture,
		RedDotItem
	}

	private int Id;

	public Action<BossPilingRewardTabItem>? ClickCallBack;

	public void SetClickCallBack(Action<BossPilingRewardTabItem> callback)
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

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		Id = data;
		if (gridIndex == 0)
		{
			ClickCallBack?.Invoke(this);
			GetExtendToggle(0).SetToggleState((EToggleState)1, false, false, false);
		}
		else
		{
			SetToggleUnCheck();
		}
		Nullable levelInfo = BossPilingConfig.Instance.GetLevelInfo(data);
		if (levelInfo.HasValue)
		{
			UUIText? text = GetText(1);
			BossPilingLevels value = levelInfo.Value;
			text.ShowTextNew(value.LevelName);
			value = levelInfo.Value;
			SetTextureByPath(value.TaskIndexTex, GetTexture(2));
			RefreshRedDot();
		}
	}

	public void RefreshRedDot()
	{
		BossPilingActivityData activityData = BossPilingModel.Instance.GetActivityData();
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(activityData.CheckLevelTaskRedDot(Id));
		}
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

	public int GetLevelId()
	{
		return Id;
	}
}
