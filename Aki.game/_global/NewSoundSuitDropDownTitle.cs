using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public class NewSoundSuitDropDownTitle : TitleItemBase<int>
{
	private enum EComponent
	{
		TxtOption,
		SuitElementItem
	}

	private VisionFetterSuitItem? VisionFetterSuitItem;

	public NewSoundSuitDropDownTitle(UUIItem uiItem)
		: base(uiItem)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	public override void ShowTemp(int data, DropDownItemBase<int> selectedItemObj)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		if (VisionFetterSuitItem == null)
		{
			VisionFetterSuitItem = new VisionFetterSuitItem(GetItem(1));
			UniTaskExtensions.ContinueWith(VisionFetterSuitItem.Init(), (Action)(() =>
			{
			}));
		}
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
		GetText(0).SetText(text, true);
		Nullable fetterGroupData = ((data > 0) ? new Nullable(PhantomBattleConfig.Instance.GetFetterGroupById(data)) : ((Nullable)null));
		VisionFetterSuitItem.Update(fetterGroupData);
		VisionFetterSuitItem.SetActive(visibility: true);
	}

	protected override void OnBeforeDestroy()
	{
		VisionFetterSuitItem?.Destroy();
	}
}
