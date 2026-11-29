using System;
using System.Collections.Generic;
using Aki.Config;
using UnrealEngine;

public class VisionEquipmentDropDownItem : DropDownItemBase<int>
{
	private enum EComponent
	{
		TogOption,
		TxtOption,
		SuitElementItem,
		CurrentNumText,
		LikeItem
	}

	private int CurrentRoleId;

	private VisionFetterSuitItem? VisionFetterSuitItem;

	public VisionEquipmentDropDownItem(UUIItem uiItem)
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
			(3, typeof(UUIText)),
			(4, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>();
	}

	protected override UUIExtendToggle? GetDropDownToggle()
	{
		return GetExtendToggle(0);
	}

	public void SetRoleId(int id)
	{
		CurrentRoleId = id;
	}

	protected override void OnShowDropDownItemBase(int data)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		List<VisionFetterRecommendInfo> roleFetterRecommendInfo = VisionRecommendModel.Instance.GetRoleFetterRecommendInfo(CurrentRoleId);
		bool uIActive = false;
		if (roleFetterRecommendInfo != null && roleFetterRecommendInfo.Count > 0)
		{
			uIActive = roleFetterRecommendInfo.Find((VisionFetterRecommendInfo item) => item.GetRecommendFetterGroupId() == data) != null;
		}
		GetItem(4).SetUIActive(uIActive);
		VisionFetterSuitItem = new VisionFetterSuitItem(GetItem(2));
		VisionFetterSuitItem.Init();
		int num = data;
		List<IPhantomItemData> list;
		string text;
		if (data > 0)
		{
			list = new List<IPhantomItemData>(PhantomBattleModel.Instance.GetVisionSortUseDataList(data));
			PhantomFetterGroup fetterGroupById = PhantomBattleConfig.Instance.GetFetterGroupById(data);
			text = ConfigMultiTextLang.GetLocalTextNew(fetterGroupById.FetterGroupName, (string)null) ?? "";
		}
		else
		{
			list = new List<IPhantomItemData>(PhantomBattleModel.Instance.GetVisionSortUseDataList());
			text = ConfigMultiTextLang.GetLocalTextNew("Text_FilterTextAllVisionFetter_Text", (string)null) ?? "";
		}
		GetText(3).SetText(list.Count.ToString(), true);
		GetText(1).SetText(text, true);
		bool flag = true;
		if (flag)
		{
			Nullable fetterGroupData = ((num > 0) ? new Nullable(PhantomBattleConfig.Instance.GetFetterGroupById(num)) : ((Nullable)null));
			VisionFetterSuitItem.Update(fetterGroupData);
		}
		VisionFetterSuitItem.SetActive(flag);
	}

	protected override void OnBeforeDestroy()
	{
		VisionFetterSuitItem?.Destroy();
	}
}
