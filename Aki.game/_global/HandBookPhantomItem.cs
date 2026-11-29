using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class HandBookPhantomItem : UiPanelBase
{
	private class EHandBookPhantomItemDefine
	{
		public const int HandBookCommonItem = 0;

		public const int NameText = 1;

		public const int HaveText = 2;

		public const int PlaceText = 3;
	}

	private HandBookCommonItem? HandBookCommonItem;

	private HandBookCommonItemData? HandBookCommonItemData;

	private THandBookPhantomItemToggleFunction? OnToggleCallback;

	public void Initialize(HandBookCommonItemData handBookCommonItemData, UUIItem? item)
	{
		HandBookCommonItemData = handBookCommonItemData;
		if (item != null)
		{
			CreateThenShowByActor(((UActorComponent)item).GetOwner());
		}
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText))
		};
	}

	protected override void OnStart()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		HandBookCommonItem = new HandBookCommonItem();
		HandBookCommonItem.Initialize(((UActorComponent)GetItem(0)).GetOwner());
		PhantomItem val = (PhantomItem)HandBookCommonItemData.Config;
		HandBookCommonItemData handBookCommonItemData = new HandBookCommonItemData();
		HandBookEntry handBookInfo = HandBookModel.Instance.GetHandBookInfo(EHandBookTabType.Phantom, val.MonsterId);
		bool flag = handBookInfo == null;
		bool isNew = handBookInfo != null && !handBookInfo.IsRead;
		handBookCommonItemData.Icon = val.Icon;
		handBookCommonItemData.IsLock = flag;
		handBookCommonItemData.IsNew = isNew;
		HandBookCommonItem.Refresh(handBookCommonItemData, isSelected: false, 0);
		HandBookCommonItem.BindOnExtendToggleClicked(OnToggleClicked);
		HandBookCommonItem.SetNewFlagVisible(false);
		UUIText text = GetText(1);
		((UUIItem)GetText(3)).SetUIActive(false);
		if (flag)
		{
			string textContentIdById = TextConfig.Instance.GetTextContentIdById("Unknown");
			text.ShowTextNew(textContentIdById);
		}
		else
		{
			text.ShowTextNew(val.MonsterName);
		}
	}

	public void BindToggleCallback(THandBookPhantomItemToggleFunction toggleFunction)
	{
		OnToggleCallback = toggleFunction;
	}

	private void OnToggleClicked(MediumItemGridExtendCallback callbackParameter)
	{
		if (OnToggleCallback != null)
		{
			OnToggleCallback(HandBookCommonItemData, 0);
		}
	}

	public void SetToggleStateForce(EToggleState state, bool bFire = false)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		HandBookCommonItem.SetSelected((int)state == 1);
	}

	public void OnSelected(bool fireEvent)
	{
		HandBookCommonItem.OnSelected(fireEvent);
	}

	protected override void OnBeforeDestroy()
	{
		HandBookCommonItem = null;
		HandBookCommonItemData = null;
		OnToggleCallback = null;
	}
}
