using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Item;
using UnrealEngine;

public class CheckInRewardItem : ActivitySubViewBase
{
	private enum EComponents
	{
		BtnReward1,
		TexIcon1,
		TxtNum1,
		SprNgNor,
		SprReceive
	}

	private int ItemId;

	private TimePointRewardData? Data;

	public Action? OnClickAction;

	protected override void OnRegisterComponent()
	{
		int num = 5;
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
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickedButton));
		BtnBindInfo = list2;
	}

	public void Refresh(TimePointRewardData data, int itemId, int num)
	{
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		ItemId = itemId;
		GetText(2).SetText($"{num}", true);
		ETimePointRewardState? eTimePointRewardState = Data?.RewardState;
		if (eTimePointRewardState.HasValue)
		{
			switch (eTimePointRewardState.GetValueOrDefault())
			{
			case ETimePointRewardState.Lock:
				((UUIItem)GetTexture(1)).SetColor(FColor.FromHex("#ffffff"));
				break;
			case ETimePointRewardState.UnlockAndUnClaimed:
				((UUIItem)GetTexture(1)).SetColor(FColor.FromHex("#ffffff"));
				break;
			case ETimePointRewardState.UnlockAndClaimed:
				((UUIItem)GetTexture(1)).SetColor(FColor.FromHex("#5d5d5d"));
				break;
			}
		}
	}

	public void SetTextIcon(string pathId)
	{
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(pathId);
		SetTextureByPath(resourcePath, GetTexture(1));
	}

	private void OnClickedButton()
	{
		TimePointRewardData? data = Data;
		if (data == null || data.RewardState != ETimePointRewardState.UnlockAndUnClaimed)
		{
			ItemController.Instance.OpenItemTipsByItemId(ItemId);
		}
		OnClickAction?.Invoke();
	}
}
