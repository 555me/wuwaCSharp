using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public class PhantomManagerConfigRemovePopItem(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum EDefine
	{
		ToggleTopLeft,
		TxtToggleLeft,
		ToggleTopRight,
		TxtToggleRight,
		TxtEchoNumber,
		ScrollEcho,
		ItemBase,
		BtnLeft,
		BtnRight,
		PanelEmpty
	}

	private enum EPhantomRemovePopState
	{
		Default = 0,
		Left = -1,
		Right = 1
	}

	private EPhantomRemovePopState CurrentSelected;

	private LoopScrollView<PhantomConfigRemoveItemGrid, PhantomItemData>? LoopScrollView;

	private IPhantomManagerApplySettingDetailInfo CurData = new PhantomManagerApplySettingDetailInfo();

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (8, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 4;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnClickedToggleL));
		num++;
		span2[num] = (2, new Action<EToggleState>(OnClickedToggleR));
		num++;
		span2[num] = (7, new Action(OnClickedClose));
		num++;
		span2[num] = (8, new Action(OnClickedConfirm));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		CurData = (OpenParam as IPhantomManagerApplySettingDetailInfo) ?? new PhantomManagerApplySettingDetailInfo();
		UUILoopScrollViewComponent? loopScrollViewComponent = GetLoopScrollViewComponent(5);
		AActor owner = ((UActorComponent)GetItem(6)).GetOwner();
		LoopScrollView = new LoopScrollView<PhantomConfigRemoveItemGrid, PhantomItemData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), OnCreateItem);
		LguiUtil.Instance.SetLocalTextNew(GetText(1), "PhantomProject_Reorganize_Des_1", new _003C_003Ez__ReadOnlySingleElementList<object>(PhantomStackUtil.GetStackUnitCountByDataList(CurData.DiscardList)));
		LguiUtil.Instance.SetLocalTextNew(GetText(3), "PhantomProject_Reorganize_Des_2", new _003C_003Ez__ReadOnlySingleElementList<object>(PhantomStackUtil.GetStackUnitCountByDataList(CurData.LockList)));
		if (CurData.DiscardList.Count != 0)
		{
			UUIExtendToggle? extendToggle = GetExtendToggle(0);
			if (extendToggle != null)
			{
				extendToggle.SetToggleState((EToggleState)1, false, false, false);
			}
			OnClickedToggleL((EToggleState)1);
		}
		else
		{
			UUIExtendToggle? extendToggle2 = GetExtendToggle(2);
			if (extendToggle2 != null)
			{
				extendToggle2.SetToggleState((EToggleState)1, false, false, false);
			}
			OnClickedToggleR((EToggleState)1);
		}
	}

	private void OnClickedToggleL(EToggleState state)
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentSelected != EPhantomRemovePopState.Left)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(4), "PhantomProject_Reorganize_Des_3", new _003C_003Ez__ReadOnlySingleElementList<object>(PhantomStackUtil.GetStackUnitCountByDataList(CurData.DiscardList)));
			CurrentSelected = EPhantomRemovePopState.Left;
			LoopScrollView.RefreshByData(CurData.DiscardList, keepContentPosition: false, null, playGridAnim: true);
			UUIExtendToggle? extendToggle = GetExtendToggle(2);
			if (extendToggle != null)
			{
				extendToggle.SetToggleState((EToggleState)0, false, false, false);
			}
			UUIItem? item = GetItem(9);
			if (item != null)
			{
				item.SetUIActive(CurData.DiscardList.Count == 0);
			}
		}
	}

	private void OnClickedToggleR(EToggleState state)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentSelected != EPhantomRemovePopState.Right)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(4), "PhantomProject_Reorganize_Des_4", new _003C_003Ez__ReadOnlySingleElementList<object>(PhantomStackUtil.GetStackUnitCountByDataList(CurData.LockList)));
			UUIExtendToggle? extendToggle = GetExtendToggle(0);
			if (extendToggle != null)
			{
				extendToggle.SetToggleState((EToggleState)0, false, false, false);
			}
			CurrentSelected = EPhantomRemovePopState.Right;
			LoopScrollView.RefreshByData(CurData.LockList, keepContentPosition: false, null, playGridAnim: true);
			UUIItem? item = GetItem(9);
			if (item != null)
			{
				item.SetUIActive(CurData.LockList.Count == 0);
			}
		}
	}

	private void OnClickedClose()
	{
		CloseMe();
	}

	private void OnClickedConfirm()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith<bool>(PhantomBattleModel.Instance.GetPhantomConfigData().DoApplyOpera(CurData), (Action<bool>)((bool value) =>
		{
			if (value)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("PhantomProject_Reorganize_Des_6");
				CloseMe();
			}
		})));
	}

	private PhantomConfigRemoveItemGrid OnCreateItem()
	{
		return new PhantomConfigRemoveItemGrid();
	}
}
