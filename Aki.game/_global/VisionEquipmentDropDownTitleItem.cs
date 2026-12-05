using System;
using System.Collections.Generic;
using Aki.Config;
using UnrealEngine;

public class VisionEquipmentDropDownTitleItem : TitleItemBase<int>
{
	private enum EComponent
	{
		TxtOption,
		SuitElementItem
	}

	private VisionFetterSuitItem? VisionFetterSuitItem;

	public VisionEquipmentDropDownTitleItem(UUIItem uiItem)
		: base(uiItem)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIItem))
		};
	}

	public override void ShowTemp(int data, DropDownItemBase<int> selectedItemObj)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		if (VisionFetterSuitItem == null)
		{
			VisionFetterSuitItem = new VisionFetterSuitItem(GetItem(1));
			VisionFetterSuitItem.Init();
		}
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
		GetText(0).SetText(text, true);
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
