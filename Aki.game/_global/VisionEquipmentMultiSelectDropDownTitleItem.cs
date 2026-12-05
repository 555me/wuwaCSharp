using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Core.Extension;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public class VisionEquipmentMultiSelectDropDownTitleItem : MultiSelectTitleItemBase<int>
{
	private enum EComponent
	{
		TxtOption,
		SuitElementItem
	}

	private VisionFetterSuitItem? VisionFetterSuitItem;

	public VisionEquipmentMultiSelectDropDownTitleItem(UUIItem uiItem)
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

	public override void ShowMultiSelectTitle(IReadOnlyList<int> dataList)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		if (VisionFetterSuitItem == null)
		{
			VisionFetterSuitItem = new VisionFetterSuitItem(GetItem(1));
			UniTaskExtensions.Forget(UniTaskExtension.Finally(VisionFetterSuitItem.Init(), (Action)(() =>
			{
			})));
		}
		bool flag = false;
		for (int num = 0; num < dataList.Count; num++)
		{
			if (dataList[num] == 0)
			{
				flag = true;
				break;
			}
		}
		if ((dataList.Count == 0) | flag)
		{
			string text = ConfigMultiTextLang.GetLocalTextNew("Text_FilterTextAllVisionFetter_Text", (string)null) ?? "";
			GetText(0).SetText(text, true);
			VisionFetterSuitItem.SetActive(visibility: false);
			return;
		}
		if (dataList.Count == 1)
		{
			int groupId = dataList[0];
			PhantomFetterGroup fetterGroupById = PhantomBattleConfig.Instance.GetFetterGroupById(groupId);
			string text2 = ConfigMultiTextLang.GetLocalTextNew(fetterGroupById.FetterGroupName, (string)null) ?? "";
			GetText(0).SetText(text2, true);
			VisionFetterSuitItem.Update(fetterGroupById);
			VisionFetterSuitItem.SetActive(visibility: true);
			return;
		}
		List<string> list = new List<string>();
		foreach (int data in dataList)
		{
			if (data > 0)
			{
				PhantomFetterGroup fetterGroupById2 = PhantomBattleConfig.Instance.GetFetterGroupById(data);
				list.Add(ConfigMultiTextLang.GetLocalTextNew(fetterGroupById2.FetterGroupName, (string)null) ?? "");
			}
		}
		GetText(0).SetText(string.Join(",", list), true);
		VisionFetterSuitItem.SetActive(visibility: false);
	}

	protected override void OnBeforeDestroy()
	{
		VisionFetterSuitItem?.Destroy();
	}
}
