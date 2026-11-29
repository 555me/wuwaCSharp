using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.Util.Layout;
using UnrealEngine;

public class HandBookFetterItem : GridProxyAbstract<PhantomFetter>
{
	protected Nullable PhantomFetter;

	protected List<HandBookCommonItemData> HandBookCommonItemDataList;

	public GenericLayoutNew<HandBookCommonItem>? ContentGenericLayout;

	private int GirdIndex;

	protected TFetterToggleFunction? FetterToggleFunction;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIItem)),
			(4, typeof(UUIText)),
			(3, typeof(UUIText)),
			(5, typeof(UUISprite)),
			(6, typeof(UUIHorizontalLayout))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnFetterToggleClicked)) };
	}

	public override void Refresh(PhantomFetter phantomFetter, bool isSelected, int gridIndex)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		PhantomFetter = phantomFetter;
		GirdIndex = gridIndex;
		((UUIItem)GetTexture(1)).SetUIActive(false);
		GetItem(2).SetUIActive(false);
		((UUIItem)GetText(3)).SetUIActive(false);
		((UUIItem)GetSprite(5)).SetUIActive(false);
		UUIText? text = GetText(4);
		PhantomFetter value = PhantomFetter.Value;
		text.ShowTextNew(value.Name);
		if (ContentGenericLayout != null)
		{
			ContentGenericLayout.ClearChildren();
		}
		ContentGenericLayout = new GenericLayoutNew<HandBookCommonItem>((UUILayoutBase)(object)GetHorizontalLayout(6), InitContentItem);
		HandBookCommonItemDataList = new List<HandBookCommonItemData>();
		ContentGenericLayout.RebuildLayoutByDataNew(HandBookCommonItemDataList);
		SetSelected(isSelected);
	}

	public int GetGirdIndex()
	{
		return GirdIndex;
	}

	public void BindFetterToggleCallback(TFetterToggleFunction fetterToggleFunction)
	{
		FetterToggleFunction = fetterToggleFunction;
	}

	private void OnFetterToggleClicked(EToggleState state)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Invalid comparison between Unknown and I4
		if (FetterToggleFunction != null && (int)state == 1)
		{
			FetterToggleFunction(this);
		}
	}

	public Nullable GetPhantomFetter()
	{
		return PhantomFetter;
	}

	private ILayoutItem<HandBookCommonItem> InitContentItem(object data, UUIItem uiItem, int index)
	{
		HandBookCommonItem handBookCommonItem = new HandBookCommonItem();
		handBookCommonItem.Initialize(((UActorComponent)uiItem).GetOwner());
		handBookCommonItem.Refresh((HandBookCommonItemData)data, isSelected: false, 0);
		handBookCommonItem.SetToggleInteractive(state: false);
		return new LayoutItem<HandBookCommonItem>
		{
			Key = index,
			Value = handBookCommonItem
		};
	}

	private void SetSelected(bool bSelected)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle extendToggle = GetExtendToggle(0);
		if (bSelected)
		{
			extendToggle.SetToggleState((EToggleState)1, false, false, false);
		}
		else
		{
			extendToggle.SetToggleState((EToggleState)0, false, false, false);
		}
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetSelected(bSelected: false);
	}

	public void SetToggleStateForce(EToggleState state, bool bFire = false)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState(state, bFire, false, false);
	}

	public override void OnSelected(bool fireEvent)
	{
		if (fireEvent)
		{
			SetToggleStateForce((EToggleState)1);
			OnFetterToggleClicked((EToggleState)1);
		}
	}

	protected override void OnBeforeDestroy()
	{
		PhantomFetter = null;
		HandBookCommonItemDataList = new List<HandBookCommonItemData>();
		if (ContentGenericLayout != null)
		{
			ContentGenericLayout.ClearChildren();
			ContentGenericLayout = null;
		}
		FetterToggleFunction = null;
	}
}
