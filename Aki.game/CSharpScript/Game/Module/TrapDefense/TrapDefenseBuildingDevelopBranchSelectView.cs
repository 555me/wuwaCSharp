using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseBuildingDevelopBranchSelectView(UiViewInfo info) : UiViewBase(info)
{
	internal class EMainView
	{
		public const int Caption = 0;

		public const int Icon = 1;

		public const int Title = 2;

		public const int PanelSelectLayout = 3;

		public const int SelectItem = 4;

		public const int StartLayout = 5;

		public const int BtnConfirm = 6;
	}

	protected TrapDefenseBuildingDevelopItemData Data;

	protected int CurSelectedId = -1;

	protected PopupCaptionItem CaptionItem;

	protected List<ITrapDefenseDevelopBranchSelectInfo> DataList = new List<ITrapDefenseDevelopBranchSelectInfo>();

	protected GenericLayout<TrapDefenseBuildingDevelopBranchSelectItem, ITrapDefenseDevelopBranchSelectInfo> Layout;

	protected bool IsInDungeon;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (6, new Action(OnClickedConfirm));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		ITrapDefenseSelectBranchData trapDefenseSelectBranchData = OpenParam as ITrapDefenseSelectBranchData;
		IsInDungeon = trapDefenseSelectBranchData.IsInDungeon;
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(IsInDungeon);
		}
		UUIButtonComponent? button = GetButton(6);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(!IsInDungeon);
		}
		CaptionItem = new PopupCaptionItem(GetItem(0));
		CaptionItem.SetCloseCallBack(OnClickedClose);
		Layout = new GenericLayout<TrapDefenseBuildingDevelopBranchSelectItem, ITrapDefenseDevelopBranchSelectInfo>((UUILayoutBase)(object)GetVerticalLayout(3), CreateItem);
		Data = trapDefenseSelectBranchData.Data;
		CurSelectedId = Data.Id;
		UpdateData();
	}

	protected override void OnBeforeDestroy()
	{
		CaptionItem = null;
		Data = null;
	}

	protected void UpdateData()
	{
		if (!Data.GetHasBranch())
		{
			CloseMe();
			return;
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(2), Data.GetName());
		SetTextureByPath(Data.GetIconPath(), GetTexture(1));
		ITrapDefenseMachineIdInfo trapDefenseMachineIdInfo = TrapDefenseModel.Instance.DecomposeMachineId(CurSelectedId);
		int branchCount = Data.GetBranchCount();
		for (int i = 1; i <= branchCount; i++)
		{
			ITrapDefenseMachineIdInfo info = new ITrapDefenseMachineIdInfo
			{
				MachineType = trapDefenseMachineIdInfo.MachineType,
				DataType = trapDefenseMachineIdInfo.DataType,
				Level = trapDefenseMachineIdInfo.Level,
				Branch = i
			};
			int num = TrapDefenseModel.Instance.ComposeMachineId(info);
			TrapDefenseDevelopBranchSelectInfo item = new TrapDefenseDevelopBranchSelectInfo
			{
				Id = num,
				IsCurLevel = (Data.Id == num),
				IsSelected = (Data.Id == num)
			};
			DataList.Add(item);
		}
		Layout.RefreshByData(DataList, () =>
		{
			UpdateSelected();
			foreach (TrapDefenseBuildingDevelopBranchSelectItem layoutItem in Layout.GetLayoutItemList())
			{
				layoutItem.GetRootItem().SetRaycastTarget(!IsInDungeon);
			}
		}, playGridAnim: true);
		CurSelectedId = ((trapDefenseMachineIdInfo.Branch > 0) ? Data.Id : (-1));
		UUIButtonComponent? button = GetButton(6);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(CurSelectedId != -1);
		}
	}

	protected void UpdateSelected()
	{
		foreach (ITrapDefenseDevelopBranchSelectInfo data in DataList)
		{
			data.IsSelected = CurSelectedId == data.Id;
		}
		foreach (TrapDefenseBuildingDevelopBranchSelectItem layoutItem in Layout.GetLayoutItemList())
		{
			layoutItem.UpdateSelected();
		}
	}

	private void OnClickedConfirm()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		if (CurSelectedId == -1)
		{
			return;
		}
		UniTaskExtensions.ContinueWith<bool>(TrapDefenseController.Instance.RequestTrapDefenseDevelopBranch(CurSelectedId), (Action<bool>)((bool task) =>
		{
			if (task)
			{
				CloseMe();
			}
		}));
	}

	private void OnClickedClose()
	{
		CloseMe();
	}

	private void OnSelectedItem(int id)
	{
		CurSelectedId = ((id == CurSelectedId) ? (-1) : id);
		UUIButtonComponent? button = GetButton(6);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(CurSelectedId != -1);
		}
		UpdateSelected();
	}

	private TrapDefenseBuildingDevelopBranchSelectItem CreateItem()
	{
		return new TrapDefenseBuildingDevelopBranchSelectItem
		{
			OnClickCb = OnSelectedItem
		};
	}
}
