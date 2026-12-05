using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ResonanceChainInfoItem : UiPanelBase
{
	private enum EComponents
	{
		NameText,
		DescriptionScrollView,
		SkillDescriptionText,
		NeedNode,
		NeedItem,
		ConfirmButtonItem,
		ActivatedItem,
		FrontItem,
		BgDescriptionText,
		BackButton,
		NeedItemNode,
		ResonanceNumSprite
	}

	private int RoleId;

	private int? ResonanceId;

	private ButtonItem? ConfirmButtonItem;

	private MediumItemGrid? NeedItem;

	private LevelSequencePlayer? SequencePlayer;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIScrollViewWithScrollbarComponent)),
			(2, typeof(UUIText)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(10, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIText)),
			(9, typeof(UUIButtonComponent)),
			(11, typeof(UUISprite))
		};
		BtnBindInfo = new List<(int, Delegate)> { (9, new Action(OnBackButtonClick)) };
	}

	protected override void OnStart()
	{
		ConfirmButtonItem = new ButtonItem(GetItem(5));
		ConfirmButtonItem.SetFunction(OnConfirmButtonClick);
		NeedItem = new MediumItemGrid();
		NeedItem.Initialize(((UActorComponent)GetItem(4)).GetOwner());
		SequencePlayer = new LevelSequencePlayer(GetRootItem());
		TermExplanationController.Instance.RegisterTextHyperlink(GetText(2), ETermExplanationViewType.Side, ETermExplanationReportType.RoleDeviceList, ETermExplanationViewAttachDirection.Right);
	}

	protected override void OnBeforeDestroy()
	{
		TermExplanationController.Instance.UnRegisterTextHyperlink(GetText(2));
	}

	private void OnConfirmButtonClick(int _)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		Nullable roleResonanceById = RoleResonanceConfig.Instance.GetRoleResonanceById(ResonanceId.Value);
		if (!roleResonanceById.HasValue)
		{
			return;
		}
		bool flag = true;
		ResonantChain value = roleResonanceById.Value;
		foreach (KeyValuePair<int, int> item in value.ActivateConsume())
		{
			int commonItemCount = InventoryModel.Instance.GetCommonItemCount(item.Key);
			flag = flag && commonItemCount >= item.Value;
		}
		if (flag)
		{
			RoleController.Instance.SendResonanceUnlockRequest(RoleId);
		}
		else
		{
			ScrollingTipsController.Instance.ShowTipsById("ResonanceItemNotEnough");
		}
	}

	private void OnBackButtonClick()
	{
		EventSystem.Instance.Emit(EEventName.OnRoleInternalViewQuit);
	}

	public void ShowItem()
	{
		SequencePlayer.PlayOrReplaySequenceByName("Start");
	}

	public void HideItem()
	{
		SequencePlayer.PlayOrReplaySequenceByName("Close");
	}

	public void Refresh(bool isTrial = false)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		Nullable roleResonanceById = RoleResonanceConfig.Instance.GetRoleResonanceById(ResonanceId.Value);
		if (!roleResonanceById.HasValue)
		{
			return;
		}
		RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(RoleId);
		RoleModel instance = RoleModel.Instance;
		ResonantChain value = roleResonanceById.Value;
		ERoleResonanceNodeState roleResonanceState = instance.GetRoleResonanceState(roleDataById, value.GroupIndex);
		value = roleResonanceById.Value;
		RefreshResonanceSprite(value.GroupIndex);
		GetItem(5).SetUIActive(roleResonanceState == ERoleResonanceNodeState.ToBeActivated && !isTrial);
		GetItem(6).SetUIActive(roleResonanceState == ERoleResonanceNodeState.Activated && !isTrial);
		GetItem(7).SetUIActive(roleResonanceState == ERoleResonanceNodeState.NeedFrontActivated && !isTrial);
		NeedItem.GetRootItem().SetUIActive(roleResonanceState != ERoleResonanceNodeState.Activated && !isTrial);
		GetItem(10).SetUIActive(roleResonanceState != ERoleResonanceNodeState.Activated && !isTrial);
		UUIText? text = GetText(0);
		value = roleResonanceById.Value;
		text.ShowTextNew(value.NodeName);
		value = roleResonanceById.Value;
		int attributesDescriptionParamsLength = value.AttributesDescriptionParamsLength;
		object[] array = new object[attributesDescriptionParamsLength];
		for (int i = 0; i < attributesDescriptionParamsLength; i++)
		{
			int num = i;
			value = roleResonanceById.Value;
			array[num] = value.AttributesDescriptionParams(i);
		}
		LguiUtil instance2 = LguiUtil.Instance;
		UUIText? text2 = GetText(2);
		value = roleResonanceById.Value;
		instance2.SetLocalTextNew(text2, value.AttributesDescription, array);
		UUIText? text3 = GetText(8);
		value = roleResonanceById.Value;
		text3.ShowTextNew(value.BgDescription);
		RoleModel instance3 = RoleModel.Instance;
		int roleId = RoleId;
		value = roleResonanceById.Value;
		bool redDotVisible = instance3.RedDotResonanceTabHoleCondition(roleId, value.GroupIndex);
		ConfirmButtonItem.SetRedDotVisible(redDotVisible);
		if (isTrial)
		{
			return;
		}
		value = roleResonanceById.Value;
		foreach (KeyValuePair<int, int> kvp in value.ActivateConsume())
		{
			PropMediumItemGrid propMediumItemGrid = new PropMediumItemGrid
			{
				ItemConfigId = kvp.Key
			};
			int commonItemCount = InventoryModel.Instance.GetCommonItemCount(kvp.Key);
			propMediumItemGrid.BottomTextId = "Text_ItemEnoughText_Text";
			if (commonItemCount < kvp.Value)
			{
				propMediumItemGrid.BottomTextId = "Text_ItemNotEnoughText_Text";
			}
			propMediumItemGrid.BottomTextParameter = new object[2] { commonItemCount, kvp.Value };
			NeedItem.Apply(propMediumItemGrid);
			NeedItem.BindOnCanExecuteChange((object? _1, bool _2, EToggleState _3) => false);
			NeedItem.BindOnExtendToggleClicked((MediumItemGridExtendCallback _) =>
			{
				ItemController.Instance.OpenItemTipsByItemId(kvp.Key);
			});
		}
	}

	public void Update(int roleId, int resonanceId, bool isTrial = false)
	{
		RoleId = roleId;
		ResonanceId = resonanceId;
		Refresh(isTrial);
	}

	private void RefreshResonanceSprite(int index)
	{
		string resourceId = $"SP_DeviceNum{index}";
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
		SetSpriteByPath(resourcePath, GetSprite(11), setSize: true);
	}

	public int? GetResonanceId()
	{
		return ResonanceId;
	}

	public UUIItem GetUiItemForGuide()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		ButtonItem? confirmButtonItem = ConfirmButtonItem;
		object obj;
		if (confirmButtonItem == null)
		{
			obj = null;
		}
		else
		{
			UUIButtonComponent? btn = confirmButtonItem.GetBtn();
			obj = ((btn != null) ? ((UActorComponent)btn).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass())) : null);
		}
		return (UUIItem)((obj is UUIItem) ? obj : null);
	}
}
