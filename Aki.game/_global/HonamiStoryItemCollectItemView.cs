using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.HonamiStory;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class HonamiStoryItemCollectItemView : GridProxyAbstract<HonamiStoryItemCollectionData>
{
	private enum EComponent
	{
		TogIllustrated,
		ItemBaseBox,
		TxtTitle,
		TxtDesc,
		SprGift
	}

	private HonamiStoryItemCollectionData? ItemData;

	private SmallItemGrid? ItemIconBox;

	public Action<int, HonamiStoryItemCollectionData>? OnClickToggleBack;

	public Func<int, bool>? CanToggleChange;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText)),
			(4, typeof(UUISprite))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClickToggle)) };
	}

	protected override void OnStart()
	{
		GetExtendToggle(0).CanExecuteChange.Bind((Func<bool>)(() => CanToggleChange == null || CanToggleChange(GridIndex)));
		ItemIconBox = new SmallItemGrid();
		ItemIconBox.Initialize(((UActorComponent)GetItem(1)).GetOwner());
	}

	public override void Refresh(HonamiStoryItemCollectionData itemData, bool isSelected, int gridIndex)
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		ItemData = itemData;
		((ULGUIBehaviour)GetExtendToggle(0)).SetEnable(ItemData.State == EHonamiStoryCollectState.Unfinished);
		((UUIItem)GetSprite(4)).SetUIActive(ItemData.State == EHonamiStoryCollectState.Finished);
		PropSmallItemGrid parameters = new PropSmallItemGrid
		{
			Data = itemData,
			ItemConfigId = itemData.Id
		};
		ItemIconBox.Apply(parameters);
		Nullable honamiStoryItem = HonamiStoryConfig.Instance.GetHonamiStoryItem(itemData.Id);
		SmallItemGrid? itemIconBox = ItemIconBox;
		HonamiStoryItem value = honamiStoryItem.Value;
		itemIconBox.SetIconByPath(value.IconSmall);
		ItemIconBox.SetQuality(itemData.Id);
		ItemIconBox.SetLockBlackVisible(itemData.State == EHonamiStoryCollectState.Unfinished);
		if (ItemData.State != EHonamiStoryCollectState.Unfinished)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(2), ItemData.Name);
			LguiUtil.Instance.SetLocalTextNew(GetText(3), ItemData.Desc);
			return;
		}
		GetText(2).SetText("???", true);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(3);
		HonamiStoryItemCollection getConfig = ItemData.GetConfig;
		instance.SetLocalTextNew(text, getConfig.Access);
	}

	public override void OnSelected(bool fireEvent)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)1, false, false, false);
	}

	public override void OnDeselected(bool fireEvent)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)0, false, false, false);
	}

	private void OnClickToggle(EToggleState toggleState)
	{
		if (ItemData != null)
		{
			OnClickToggleBack?.Invoke(GridIndex, ItemData);
		}
	}
}
