using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

internal class MowingTowerRewardTabItem : GridProxyAbstract<MowingTowerLevelDetailInfo>
{
	private MowingTowerLevelDetailInfo? LevelData;

	public Action<MowingTowerRewardTabItem>? ClickCallBack;

	public void SetClickCallBack(Action<MowingTowerRewardTabItem> callback)
	{
		ClickCallBack = callback;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIText)),
			(2, typeof(UUITexture)),
			(3, typeof(UUIItem))
		};
		int num = 1;
		List<(int, Delegate)> list = new List<(int, Delegate)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Delegate)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, new Action<EToggleState>(OnClickToggle));
		BtnBindInfo = list;
	}

	public override void Refresh(MowingTowerLevelDetailInfo data, bool isSelected, int gridIndex)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		LevelData = data;
		if (gridIndex == 0)
		{
			ClickCallBack?.Invoke(this);
			GetExtendToggle(0).SetToggleState((EToggleState)1, false, false, false);
		}
		else
		{
			SetToggleUnCheck();
		}
		Nullable config = data.GetConfig();
		if (config.HasValue)
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(1);
			MowTowerLevelsRe value = config.Value;
			instance.SetLocalTextNew(text, value.RewardName);
			value = config.Value;
			SetTextureByPath(value.RewardTexture, GetTexture(2));
		}
	}

	private void OnClickToggle(EToggleState toggleState)
	{
		ClickCallBack?.Invoke(this);
	}

	public void SetToggleUnCheck()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)0, false, false, false);
	}

	public int? GetLevelId()
	{
		return LevelData?.GetId();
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
