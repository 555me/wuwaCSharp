using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseBuildingDevelopBottomItem : UiPanelBase
{
	private class EDefine
	{
		public const int ContentLayout = 0;

		public const int PanelItemLayout = 1;

		public const int Item = 2;

		public const int BtnQuickEquipped = 3;

		public const int TxtBtn = 4;

		public const int BtnConfirm = 5;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TrapDefenseBuildingDevelopBottomItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TrapDefenseBuildingDevelopBottomItem trapDefenseBuildingDevelopBottomItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e0;
				}
				UUIItem? item = trapDefenseBuildingDevelopBottomItem.GetItem(0);
				if (item != null)
				{
					item.SetUIActive(trapDefenseBuildingDevelopBottomItem.IsInDungeon);
				}
				if (trapDefenseBuildingDevelopBottomItem.IsInDungeon)
				{
					trapDefenseBuildingDevelopBottomItem.Layout = new GenericLayout<TrapDefenseBuildingDevelopBottomGrid, TrapDefenseBuildingSlotData>((UUILayoutBase)(object)trapDefenseBuildingDevelopBottomItem.GetHorizontalLayout(1), trapDefenseBuildingDevelopBottomItem.CreateItem);
					trapDefenseBuildingDevelopBottomItem.DataList = TrapDefenseModel.Instance.ViewModelBuildingDevelop.GetSlotData();
					UniTask val2 = trapDefenseBuildingDevelopBottomItem.Layout.RefreshByDataAsync(trapDefenseBuildingDevelopBottomItem.DataList, playGridAnim: true);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
						return;
					}
					goto IL_00e0;
				}
				goto end_IL_000e;
				IL_00e0:
				val.GetResult();
				trapDefenseBuildingDevelopBottomItem.Layout.SelectGridProxy(0, fireEvent: true);
				TrapDefenseLevelData curInstToLevelData = TrapDefenseModel.Instance.GetCurInstToLevelData();
				bool uIActive = curInstToLevelData.Config.RecommendBuildingTypeLength > 0 || curInstToLevelData.Config.RecommendAuxiliaryTypeLength > 0;
				UUIButtonComponent? button = trapDefenseBuildingDevelopBottomItem.GetButton(3);
				if (button != null)
				{
					((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(uIActive);
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	protected GenericLayout<TrapDefenseBuildingDevelopBottomGrid, TrapDefenseBuildingSlotData> Layout;

	protected List<TrapDefenseBuildingSlotData> DataList = new List<TrapDefenseBuildingSlotData>();

	protected TrapDefenseBuildingDevelopItemData MenuData;

	protected int CurSelectedIndex;

	protected bool HasInit;

	protected bool IsInDungeon;

	public TrapDefenseBuildingDevelopBottomItem(bool isInDungeon)
	{
		IsInDungeon = isInDungeon;
	}

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnClickedQuickEquip));
		num++;
		span2[num] = (5, new Action(OnClickedUnload));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__9))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnClickedUnload()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		TrapDefenseModel.Instance.ViewModelBuildingDevelop.EquipOrgan(CurSelectedIndex, MenuData);
	}

	private void OnClickedQuickEquip()
	{
		TrapDefenseModel.Instance.ViewModelBuildingDevelop.QuickEquipOrgan();
	}

	private void OnClickedItem(TrapDefenseBuildingSlotData slot)
	{
		TrapDefenseBuildingDevelopItemData slotData = slot.GetSlotData();
		if (slotData != null)
		{
			EventSystem.Instance.Emit(EEventName.TrapDefenseBuildingBottomSelectUpdate, slotData);
		}
		CurSelectedIndex = slot.GetIndex();
		if (slotData == MenuData)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(4), "TowerDefense_Battle_Unload");
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(4), GetEquipTxt(slotData));
		}
		Layout.DeselectCurrentGridProxy();
		Layout?.SelectGridProxy(CurSelectedIndex);
	}

	private bool CanExecuteChange(TrapDefenseBuildingSlotData slot)
	{
		if (!HasInit)
		{
			HasInit = true;
			return true;
		}
		if (CurSelectedIndex == slot.GetIndex())
		{
			return false;
		}
		return true;
	}

	private TrapDefenseBuildingDevelopBottomGrid CreateItem()
	{
		return new TrapDefenseBuildingDevelopBottomGrid
		{
			OnClickCb = OnClickedItem,
			CanExecuteChangeCb = CanExecuteChange
		};
	}

	public TrapDefenseBuildingDevelopItemData CheckCurSlotEmpty()
	{
		return DataList[CurSelectedIndex].GetSlotData();
	}

	public void SetMenuSelectedData(TrapDefenseBuildingDevelopItemData data)
	{
		MenuData = data;
		TrapDefenseBuildingDevelopItemData slotData = DataList[CurSelectedIndex].GetSlotData();
		if (data == slotData)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(4), "TowerDefense_Battle_Unload");
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(4), GetEquipTxt(data));
		}
	}

	public void UpdateSlot()
	{
		foreach (TrapDefenseBuildingDevelopBottomGrid layoutItem in Layout.GetLayoutItemList())
		{
			layoutItem.UpdateData();
		}
	}

	public void UpdateEquipTxt()
	{
		if (DataList[CurSelectedIndex].GetSlotData() == MenuData)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(4), "TowerDefense_Battle_Unload");
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(4), GetEquipTxt(MenuData));
		}
	}

	private string GetEquipTxt(TrapDefenseBuildingDevelopItemData data)
	{
		if (data == null)
		{
			return "TowerDefense_Battle_Equip";
		}
		if (!data.IsBuilding)
		{
			return "TowerDefense_Battle_Equip_Auxiliary";
		}
		return "TowerDefense_Battle_Equip";
	}

	public List<CommonDragItemLogic<TrapDefenseBuildingDevelopDragDataItem, TrapDefenseBuildingDevelopItemData>> InitBottomDragLogic()
	{
		List<CommonDragItemLogic<TrapDefenseBuildingDevelopDragDataItem, TrapDefenseBuildingDevelopItemData>> list = new List<CommonDragItemLogic<TrapDefenseBuildingDevelopDragDataItem, TrapDefenseBuildingDevelopItemData>>();
		foreach (TrapDefenseBuildingDevelopBottomGrid layoutItem in Layout.GetLayoutItemList())
		{
			TrapDefenseBuildingDevelopBottomInfoItem dataItem = layoutItem.GetDataItem();
			CommonDragItemLogic<TrapDefenseBuildingDevelopDragDataItem, TrapDefenseBuildingDevelopItemData> commonDragItemLogic = new CommonDragItemLogic<TrapDefenseBuildingDevelopDragDataItem, TrapDefenseBuildingDevelopItemData>(dataItem.GetRootItem(), dataItem.GetDragComp(), layoutItem.GridIndex, CreateDragDataItem);
			dataItem.SetDragLogic(commonDragItemLogic);
			list.Add(commonDragItemLogic);
		}
		return list;
	}

	public List<TrapDefenseBuildingDevelopBottomInfoItem> InitBottomDragItem()
	{
		List<TrapDefenseBuildingDevelopBottomInfoItem> list = new List<TrapDefenseBuildingDevelopBottomInfoItem>();
		foreach (TrapDefenseBuildingDevelopBottomGrid layoutItem in Layout.GetLayoutItemList())
		{
			list.Add(layoutItem.GetDataItem());
		}
		return list;
	}

	private TrapDefenseBuildingDevelopDragDataItem CreateDragDataItem()
	{
		return new TrapDefenseBuildingDevelopDragDataItem();
	}
}
