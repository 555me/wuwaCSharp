using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Cook;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Manufacture.Common;

public class ManufactureHelpRoleView : UiViewBase
{
	private class EHelpRoleDefine
	{
		public const int HelpRoleLoopScroll = 0;

		public const int HelpRoleItem = 1;

		public const int ConfirmButton = 2;

		public const int TxtConfirm = 3;
	}

	public class HelpRoleItem : GridProxyAbstract<ICommonRoleItemData>
	{
		private class EHelpRoleItemDefine
		{
			public const int HelpRoleExtendToggle = 0;

			public const int RoleNameText = 1;

			public const int CommonInfoText = 2;

			public const int ItemGridItem = 3;
		}

		private ICommonRoleItemData? ItemData;

		private SmallItemGrid? ItemGrid;

		private Action<int>? OnClickedCallback;

		protected override void OnRegisterComponent()
		{
			int num = 4;
			List<(int, Type)> list = new List<(int, Type)>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
			int num2 = 0;
			span[num2] = (0, typeof(UUIExtendToggle));
			num2++;
			span[num2] = (1, typeof(UUIText));
			num2++;
			span[num2] = (2, typeof(UUIText));
			num2++;
			span[num2] = (3, typeof(UUIItem));
			ComponentRegisterInfos = list;
			num2 = 1;
			List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
			CollectionsMarshal.SetCount(list2, num2);
			Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
			num = 0;
			span2[num] = (0, new Action<EToggleState>(OnClick));
			BtnBindInfo = list2;
		}

		protected override void OnStart()
		{
			ItemGrid = new SmallItemGrid();
			ItemGrid.Initialize(((UActorComponent)GetItem(3)).GetOwner());
		}

		public override void Refresh(ICommonRoleItemData data, bool isSelected, int gridIndex)
		{
			ItemData = data;
			CharacterSmallItemGrid parameters = new CharacterSmallItemGrid
			{
				Data = data,
				ItemConfigId = data.RoleId,
				IsCookUp = data.IsBuff,
				IsReceivedVisible = (CookModel.Instance.CurrentCookRoleId == data.RoleId)
			};
			ItemGrid.Apply(parameters);
			SetName();
			SetInfoText();
			Selected(isSelected, fireEvent: false);
			GetText(2).OnSelfLanguageChange.Bind((Action)SetInfoText);
		}

		public override void Clear()
		{
			((FScriptDelegate)GetText(2).OnSelfLanguageChange).Unbind();
		}

		protected override void OnBeforeDestroy()
		{
			ItemGrid = null;
		}

		private void SetName()
		{
			GetText(1).SetText(ItemData.RoleName, true);
		}

		private void SetInfoText()
		{
			if (CommonManager.Instance.CheckIsBuff(ItemData.RoleId, ItemData.ItemId))
			{
				string infoText = CommonManager.Instance.GetInfoText(ItemData.RoleId);
				GetText(2).SetText(infoText, true);
			}
			else
			{
				string textById = TextConfig.Instance.GetTextById(CommonManager.Instance.GetDefaultRoleText());
				GetText(2).SetText(textById, true);
			}
		}

		public void BindOnClickedCallback(Action<int> onItemButtonClicked)
		{
			OnClickedCallback = onItemButtonClicked;
		}

		public override void OnSelected(bool fireEvent)
		{
			Selected(bSelected: true);
		}

		public override void OnDeselected(bool fireEvent)
		{
			Selected(bSelected: false);
		}

		private void Selected(bool bSelected, bool fireEvent = true)
		{
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			UUIExtendToggle extendToggle = GetExtendToggle(0);
			if (bSelected)
			{
				extendToggle.SetToggleState((EToggleState)1, fireEvent, false, false);
			}
			else
			{
				extendToggle.SetToggleState((EToggleState)0, false, false, false);
			}
		}

		private void OnClick(EToggleState state)
		{
			if (OnClickedCallback != null)
			{
				OnClickedCallback(ItemData.RoleId);
			}
		}
	}

	private LoopScrollView<HelpRoleItem, ICommonRoleItemData>? RoleItemScrollView;

	private List<ICommonRoleItemData>? RoleItemDataList;

	private int ItemId;

	private int CurrentSelectedRoleId;

	public ManufactureHelpRoleView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnConfirm));
		BtnBindInfo = list2;
	}

	protected override void OnBeforeDestroy()
	{
		if (RoleItemScrollView != null)
		{
			RoleItemScrollView.ClearGridProxies();
			RoleItemScrollView = null;
		}
	}

	protected override void OnStart()
	{
		UUILoopScrollViewComponent? loopScrollViewComponent = GetLoopScrollViewComponent(0);
		AActor owner = ((UActorComponent)GetItem(1)).GetOwner();
		RoleItemScrollView = new LoopScrollView<HelpRoleItem, ICommonRoleItemData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), OnGridProxyCreate);
		LguiUtil.Instance.SetLocalText(GetText(3), "ComposeSelectRoleButtonText");
		EventSystem.Instance.Emit(EEventName.SwitchViewType, EViewType.RoleViewType);
		ItemId = (int)OpenParam;
		CurrentSelectedRoleId = CommonManager.Instance.GetCurrentRoleId().Value;
		RefreshHelpRoleScroll();
	}

	protected override void OnBeforeShow()
	{
		ChildPopView?.PopItem?.SetTexBgVisible(bVisible: false);
	}

	private HelpRoleItem OnGridProxyCreate()
	{
		HelpRoleItem helpRoleItem = new HelpRoleItem();
		helpRoleItem.BindOnClickedCallback(RefreshConfirm);
		return helpRoleItem;
	}

	private void RefreshHelpRoleScroll()
	{
		RoleItemDataList = CommonManager.Instance.GetHelpRoleItemDataList(ItemId);
		RoleItemScrollView.ReloadData(RoleItemDataList);
		SetSelectedRoleItem();
	}

	private void SetSelectedRoleItem()
	{
		int i = 0;
		RoleItemScrollView.DeselectCurrentGridProxy();
		for (; i < RoleItemDataList.Count && CurrentSelectedRoleId != RoleItemDataList[i].RoleId; i++)
		{
		}
		RoleItemScrollView.ScrollToGridIndex(i);
		RoleItemScrollView.SelectGridProxy(i);
	}

	private void RefreshConfirm(int roleId)
	{
		CurrentSelectedRoleId = roleId;
		int i = 0;
		RoleItemScrollView.DeselectCurrentGridProxy();
		for (; i < RoleItemDataList.Count && roleId != RoleItemDataList[i].RoleId; i++)
		{
		}
		if (RoleItemScrollView.IsGridDisplaying(i))
		{
			RoleItemScrollView.SelectGridProxy(i);
			RoleItemScrollView.RefreshGridProxy(i);
		}
	}

	private void OnConfirm()
	{
		CommonManager.Instance.SetCurrentRoleId(CurrentSelectedRoleId);
		UiManager.Instance.CloseView(EUiViewName.ManufactureHelpRoleView);
		EventSystem.Instance.Emit(EEventName.CloseHelpRole);
	}
}
