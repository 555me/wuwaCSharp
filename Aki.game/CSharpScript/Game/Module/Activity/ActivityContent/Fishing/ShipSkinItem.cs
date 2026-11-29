using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

internal class ShipSkinItem : GridProxyAbstract<int>
{
	private class EShipSkinItemComponent
	{
		public const int Toggle = 0;

		public const int Texture = 1;

		public const int NameText = 2;

		public const int CurrentItem = 3;

		public const int LockItem = 4;

		public const int RedDotItem = 5;
	}

	public int SkinId;

	public Action<UUIExtendToggle, int>? ClickFunc;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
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
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		SkinId = data;
		FishingShipSkin fishingShipSkinConfig = FishingConfig.Instance.GetFishingShipSkinConfig(data);
		LguiUtil.Instance.SetLocalTextNew(GetText(2), fishingShipSkinConfig.Name);
		SetTextureByPath(fishingShipSkinConfig.BigTexture, GetTexture(1));
		bool flag = SkinId == FishingModel.Instance.GetShipData().GetCurrentSkinId();
		GetItem(3).SetUIActive(flag);
		GetExtendToggle(0).SetToggleState((EToggleState)(flag ? 1 : 0), false, false, false);
		bool flag2 = FishingModel.Instance.UnlockShipSkin.Contains(SkinId);
		GetItem(4).SetUIActive(!flag2);
		bool flag3 = NewFlagModel.Instance.HasNewFlag(ELocalStoragePlayerKey.FishingShipSkinRecord, SkinId);
		if (flag2)
		{
			GetItem(5).SetUIActive(!flag3);
		}
		else
		{
			GetItem(5).SetUIActive(false);
		}
	}

	private void OnClickToggle(EToggleState toggleState)
	{
		ClickFunc?.Invoke(GetExtendToggle(0), SkinId);
		GetItem(5).SetUIActive(false);
	}

	public void SelectToggle()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)1, false, false, false);
		ClickFunc?.Invoke(GetExtendToggle(0), SkinId);
		GetItem(5).SetUIActive(false);
	}
}
