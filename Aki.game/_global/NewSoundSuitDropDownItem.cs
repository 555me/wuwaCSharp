using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using UnrealEngine;

public class NewSoundSuitDropDownItem : DropDownItemBase<int>
{
	private enum EComponent
	{
		TogOption,
		TxtOption,
		SuitElementItem,
		CurrentNumText,
		LikeItem
	}

	private VisionFetterSuitItem? VisionFetterSuitItem;

	public NewSoundSuitDropDownItem(UUIItem uiItem)
		: base(uiItem)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
		BtnBindInfo = new List<(int, Delegate)>();
	}

	protected override void OnStart()
	{
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIText? text = GetText(3);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(false);
		}
	}

	protected override UUIExtendToggle? GetDropDownToggle()
	{
		return GetExtendToggle(0);
	}

	protected override void OnShowDropDownItemBase(int data)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		VisionFetterSuitItem = new VisionFetterSuitItem(GetItem(2));
		VisionFetterSuitItem.Init();
		string text = "";
		if (data > 0)
		{
			PhantomFetterGroup fetterGroupById = PhantomBattleConfig.Instance.GetFetterGroupById(data);
			text = ConfigMultiTextLang.GetLocalTextNew(fetterGroupById.FetterGroupName, (string)null) ?? "";
		}
		else
		{
			text = ConfigMultiTextLang.GetLocalTextNew("Text_FilterTextAllVisionFetter_Text", (string)null) ?? "";
		}
		GetText(1).SetText(text, true);
		bool flag = true;
		if (flag)
		{
			Nullable fetterGroupData = ((data > 0) ? new Nullable(PhantomBattleConfig.Instance.GetFetterGroupById(data)) : ((Nullable)null));
			VisionFetterSuitItem.Update(fetterGroupData);
		}
		VisionFetterSuitItem.SetActive(flag);
	}

	protected override void OnBeforeDestroy()
	{
		VisionFetterSuitItem?.Destroy();
	}
}
