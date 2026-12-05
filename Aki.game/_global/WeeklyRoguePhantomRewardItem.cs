using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class WeeklyRoguePhantomRewardItem : GridProxyAbstract<WeeklyRoguePhantomRewardInfo>
{
	private enum EDefine
	{
		Item,
		TxtName,
		BtnReduce,
		Toggle,
		ElementLayout,
		ElementItem,
		PanelLock
	}

	protected WeeklyRoguePhantomRewardInfo Data;

	protected int SilentAreaId;

	protected GenericLayout<WeeklyRogueRewardFetterItem, int>? ElementLayout;

	protected InventoryGiftCellItem InventoryGiftItem;

	public Func<int, bool>? IsSelectOnCb;

	public Action<UUIExtendToggle, UUIButtonComponent, int, bool>? OnToggleStateChangeFunction;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIText)),
			(2, typeof(UUIButtonComponent)),
			(3, typeof(UUIExtendToggle)),
			(4, typeof(UUIHorizontalLayout)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (2, new Action(OnClickReduce)) };
	}

	protected override void OnStart()
	{
		InventoryGiftItem = new InventoryGiftCellItem();
		InventoryGiftItem.Initialize(((UActorComponent)GetItem(0)).GetOwner());
		GetExtendToggle(3).OnStateChange.Add((Action<EToggleState>)OnToggleStateChange);
		ElementLayout = new GenericLayout<WeeklyRogueRewardFetterItem, int>((UUILayoutBase)(object)GetHorizontalLayout(4), CreateFetter);
	}

	public override void Refresh(WeeklyRoguePhantomRewardInfo data, bool isSelected, int gridIndex)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		Nullable blackFlowerConfig = WeeklyRogueConfig.Instance.GetBlackFlowerConfig(data.AreaAwardId);
		if (!blackFlowerConfig.HasValue)
		{
			return;
		}
		RogueWeeklyBF value = blackFlowerConfig.Value;
		SilentAreaId = value.Id;
		value = blackFlowerConfig.Value;
		GiftItemData giftItemData = new GiftItemData(value.ShowItemId, 0, 0);
		InventoryGiftItem.RefreshByConfigId(giftItemData);
		List<int> list = new List<int>();
		value = blackFlowerConfig.Value;
		list.Add(value.IconId1);
		value = blackFlowerConfig.Value;
		list.Add(value.IconId2);
		List<int> data2 = list;
		ElementLayout?.RefreshByData(data2);
		AdventureGuideConfig instance = AdventureGuideConfig.Instance;
		value = blackFlowerConfig.Value;
		Nullable silentAreaDetectionConfById = instance.GetSilentAreaDetectionConfById(value.SilentAreaDetectionId);
		LguiUtil instance2 = LguiUtil.Instance;
		UUIText? text = GetText(1);
		SilentAreaDetection value2 = silentAreaDetectionConfById.Value;
		instance2.SetLocalTextNew(text, value2.Name);
		UUIItem? item = GetItem(6);
		if (item != null)
		{
			item.SetUIActive(!data.IsActive);
		}
		if (!data.IsActive)
		{
			UUIButtonComponent? button = GetButton(2);
			if (button != null)
			{
				((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(false);
			}
			UUIExtendToggle? extendToggle = GetExtendToggle(3);
			if (extendToggle != null)
			{
				((ULGUIBehaviour)extendToggle).RootUIComp.Get().SetRaycastTarget(false);
			}
		}
		else
		{
			UUIExtendToggle? extendToggle2 = GetExtendToggle(3);
			if (extendToggle2 != null)
			{
				((ULGUIBehaviour)extendToggle2).RootUIComp.Get().SetRaycastTarget(true);
			}
			if (IsSelectOnCb != null)
			{
				SetSelected(IsSelectOnCb(data.AreaAwardId));
			}
		}
	}

	private WeeklyRogueRewardFetterItem CreateFetter()
	{
		return new WeeklyRogueRewardFetterItem();
	}

	public override void OnSelected(bool fireEvent)
	{
		if (IsSelectOnCb != null)
		{
			SetSelected(IsSelectOnCb(SilentAreaId));
		}
	}

	private void SetSelected(bool bSelectOn, bool bFireEvent = false)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(3).SetToggleState((EToggleState)(bSelectOn ? 1 : 0), bFireEvent, false, false);
		((ULGUIBehaviour)GetButton(2)).RootUIComp.Get().SetUIActive(bSelectOn);
	}

	private void OnClickReduce()
	{
		SetSelected(bSelectOn: false, bFireEvent: true);
	}

	private void OnToggleStateChange(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		bool flag = (int)state == 1;
		((ULGUIBehaviour)GetButton(2)).RootUIComp.Get().SetUIActive(flag);
		if (OnToggleStateChangeFunction != null)
		{
			OnToggleStateChangeFunction(GetExtendToggle(3), GetButton(2), SilentAreaId, flag);
		}
	}
}
