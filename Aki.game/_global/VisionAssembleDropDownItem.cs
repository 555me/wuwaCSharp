using System;
using System.Collections.Generic;
using Aki.Config;
using UnrealEngine;

public class VisionAssembleDropDownItem : DropDownItemBase<int>
{
	private enum EComponent
	{
		TogOption,
		TxtOption,
		SuitElementItem,
		CurrentNumText
	}

	private VisionFetterSuitItem? VisionFetterSuitItem;

	public VisionAssembleDropDownItem(UUIItem uiItem)
		: base(uiItem)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)>();
	}

	protected override UUIExtendToggle? GetDropDownToggle()
	{
		return GetExtendToggle(0);
	}

	protected override void OnShowDropDownItemBase(int data)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		VisionFetterSuitItem = new VisionFetterSuitItem(GetItem(2));
		VisionFetterSuitItem.Init();
		string text;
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
		GetText(3).SetText("", true);
		Nullable fetterGroupData = ((data > 0) ? new Nullable(PhantomBattleConfig.Instance.GetFetterGroupById(data)) : ((Nullable)null));
		VisionFetterSuitItem.Update(fetterGroupData);
		VisionFetterSuitItem.SetActive(visibility: true);
	}

	protected override void OnBeforeDestroy()
	{
		VisionFetterSuitItem?.Destroy();
	}
}
