using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class FishingHandBookItem : GridProxyAbstract<int>
{
	private class EComponentDefine
	{
		public const int Toggle = 0;

		public const int ItemSmallItem = 1;

		public const int NameText = 2;

		public const int NewItem = 3;

		public const int FishItemTexture = 4;

		public const int QualitySprite = 5;
	}

	public Action<int, UUIExtendToggle, int>? OnClickToggleCallBack;

	private int ItemId;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		num2++;
		span[num2] = (5, typeof(UUISprite));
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
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		ItemId = data;
		Nullable fishingItemConfig = FishingConfig.Instance.GetFishingItemConfig(ItemId);
		if (fishingItemConfig.HasValue)
		{
			bool flag = !FishingModel.Instance.FishingItemHandBookDataMap.TryGetValue(ItemId, out IFishingHandBook _);
			FishingItem value2;
			string localTextNew;
			if (!flag)
			{
				value2 = fishingItemConfig.Value;
				localTextNew = ConfigMultiTextLang.GetLocalTextNew(value2.Name, (string)null);
			}
			else
			{
				localTextNew = ConfigMultiTextLang.GetLocalTextNew("FishingLockItemName", (string)null);
			}
			string text = localTextNew;
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text2 = GetText(2);
			object[] array = new object[2];
			value2 = fishingItemConfig.Value;
			array[0] = value2.IllustratedNum.ToString();
			array[1] = text;
			instance.SetLocalTextNew(text2, "Fishing_ArchiveTitle", new _003C_003Ez__ReadOnlyArray<object>(array));
			value2 = fishingItemConfig.Value;
			SetTextureByPath(value2.Icon, GetTexture(4));
			SetTextureMaterialActive(!flag);
			GetExtendToggle(0).SetToggleState((EToggleState)(isSelected ? 1 : 0), false, false, false);
			value2 = fishingItemConfig.Value;
			int quality = value2.Quality;
			Nullable qualityConfig = ItemConfig.Instance.GetQualityConfig(quality);
			object obj;
			if (!qualityConfig.HasValue)
			{
				obj = null;
			}
			else
			{
				QualityInfo valueOrDefault = qualityConfig.GetValueOrDefault();
				obj = valueOrDefault.BackgroundSprite;
			}
			string path = (string)obj;
			SetSpriteByPath(path, GetSprite(5), setSize: false);
			bool flag2 = NewFlagModel.Instance.HasNewFlag(ELocalStoragePlayerKey.FishingHandBookItemRecord, ItemId);
			if (!flag)
			{
				GetItem(3).SetUIActive(!flag2);
			}
			else
			{
				GetItem(3).SetUIActive(false);
			}
		}
	}

	public override void Clear()
	{
		EventSystem.Instance.Emit(EEventName.FinishGuideStepByEvent, "FishingHandBookItem");
	}

	private void OnClickToggle(EToggleState toggleState)
	{
		OnClickToggleCallBack?.Invoke(ItemId, GetExtendToggle(0), GridIndex);
	}

	public override void OnSelected(bool fireEvent)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		GetItem(3).SetUIActive(false);
		if (fireEvent)
		{
			GetExtendToggle(0).SetToggleState((EToggleState)1, true, false, false);
		}
	}

	private void SetTextureMaterialActive(bool value)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		if (value)
		{
			((UUIBatchGeometryRenderable)GetTexture(4)).SetCustomMaterialScalarParameter(FishingDefine.materialProgressName, 1f);
		}
		else
		{
			((UUIBatchGeometryRenderable)GetTexture(4)).SetCustomMaterialScalarParameter(FishingDefine.materialProgressName, 0f);
		}
	}
}
