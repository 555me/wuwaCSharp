using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseBuildingDevelopTypeItem : GridProxyAbstract<TrapDefenseBuildingTypeData>
{
	private class EItemType
	{
		public const int Icon = 0;

		public const int Title = 1;

		public const int Layout = 2;

		public const int ItemBase = 3;

		public const int PanelIcon = 4;
	}

	private TrapDefenseBuildingTypeData Data;

	private List<TrapDefenseBuildingDevelopItemData> DataList = new List<TrapDefenseBuildingDevelopItemData>();

	private UUIScrollViewWithScrollbarComponent ScrollParent;

	private bool IsRefreshed;

	public Action<TrapDefenseBuildingDevelopTypeGridItem, TrapDefenseBuildingDevelopItemData> OnPointerDownCb;

	public Action<TrapDefenseBuildingDevelopTypeGridItem, TrapDefenseBuildingDevelopItemData> OnPointerUpCb;

	protected GenericLayout<TrapDefenseBuildingDevelopTypeGridItem, TrapDefenseBuildingDevelopItemData> Layout;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIGridLayout));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		Layout = new GenericLayout<TrapDefenseBuildingDevelopTypeGridItem, TrapDefenseBuildingDevelopItemData>((UUILayoutBase)(object)GetGridLayout(2), InitGridItem);
	}

	private TrapDefenseBuildingDevelopTypeGridItem InitGridItem()
	{
		return new TrapDefenseBuildingDevelopTypeGridItem
		{
			OnItemClickCallback = OnClickItem,
			CanExecuteChangeCb = CanExecuteChange,
			OnPointDownCb = OnPointerDown,
			OnPointUpCb = OnPointerUp
		};
	}

	public void SetScrollParent(UUIScrollViewWithScrollbarComponent scroll)
	{
		ScrollParent = scroll;
	}

	public bool GetChildRefreshed()
	{
		return IsRefreshed;
	}

	public override void Refresh(TrapDefenseBuildingTypeData data, bool isSelected, int gridIndex)
	{
		Data = data;
		DataList = data.GetDataList();
		if (data.IsInDungeon && data.Type == ETrapDefenseMachineType.Auxiliary)
		{
			RefreshAuxiliaryTabName();
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(1), data.GetTitleId());
		}
		IsRefreshed = false;
		Layout.RefreshByData(DataList, () =>
		{
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Expected Obj, but got Unknown
			SetInitSelect();
			IsRefreshed = true;
			if (ScrollParent != null)
			{
				TimerSystem.Instance.Next((TTimerAction)((float _) =>
				{
					//IL_000c: Unknown result type (might be due to invalid IL or missing references)
					//IL_0018: Expected Obj, but got Unknown
					TimerSystem.Instance.Next((TTimerAction)((float num) =>
					{
						//IL_0002: Unknown result type (might be due to invalid IL or missing references)
						FVector2D val = new FVector2D();
						UUIScrollViewWithScrollbarComponent scrollParent = ScrollParent;
						if (scrollParent != null)
						{
							scrollParent.ScrollToTop(ref val, RootItem, false);
						}
						ScrollParent = null;
					}), (Stat)null, (string)null);
				}), (Stat)null, (string)null);
			}
		}, playGridAnim: true);
	}

	private void RefreshAuxiliaryTabName()
	{
		List<TrapDefenseBuildingSlotData> slotData = TrapDefenseModel.Instance.ViewModelBuildingDevelop.GetSlotData();
		int num = 0;
		foreach (TrapDefenseBuildingSlotData item in slotData)
		{
			TrapDefenseBuildingDevelopItemData slotData2 = item.GetSlotData();
			if (slotData2 != null)
			{
				num += ((!(slotData2?.IsBuilding ?? false)) ? 1 : 0);
			}
		}
		float auxiliaryLimit = TrapDefenseModel.Instance.BattleData.GetAuxiliaryLimit();
		LguiUtil.Instance.SetLocalTextNew(GetText(1), Data.GetTitleId(), new _003C_003Ez__ReadOnlyArray<object>(new object[2] { num, auxiliaryLimit }));
	}

	public void UpdateEquipped()
	{
		if (Data.IsInDungeon && Data.Type == ETrapDefenseMachineType.Auxiliary)
		{
			RefreshAuxiliaryTabName();
		}
		foreach (TrapDefenseBuildingDevelopTypeGridItem layoutItem in Layout.GetLayoutItemList())
		{
			layoutItem.UpdateState();
		}
	}

	public void SetInitSelect()
	{
		if (Data.CurSelectedData != null)
		{
			int num = DataList.IndexOf(Data.CurSelectedData);
			Layout.SelectGridProxy(num);
			Layout.GetLayoutItemByIndex(num)?.OnForceSelected();
			EventSystem.Instance.Emit(EEventName.TrapDefenseBuildingDevelopSelectUpdate, Data.CurSelectedData);
		}
		else
		{
			Layout.DeselectCurrentGridProxy();
		}
	}

	public void CheckSelectedIsInTypeItem(TrapDefenseBuildingDevelopItemData data)
	{
		Layout.DeselectCurrentGridProxy();
		if (Data.PlacementType == data.GetPlacementType())
		{
			int gridIndex = DataList.IndexOf(data);
			Layout?.SelectGridProxy(gridIndex);
		}
	}

	public bool CheckBottomItemIsInTypeItem(TrapDefenseBuildingDevelopItemData data)
	{
		Layout.DeselectCurrentGridProxy();
		if (Data.PlacementType != data.GetPlacementType())
		{
			return false;
		}
		int num = DataList.IndexOf(data);
		Layout?.SelectGridProxy(num);
		Layout.GetLayoutItemByIndex(num)?.OnForceSelected();
		return true;
	}

	private void OnClickItem(TrapDefenseBuildingDevelopItemData data)
	{
		TrapDefenseBuildingDevelopItemData curSelectedData = Data.CurSelectedData;
		EventSystem.Instance.Emit(EEventName.TrapDefenseBuildingDevelopSelectUpdate, data);
		if (curSelectedData != null)
		{
			int index = DataList.IndexOf(curSelectedData);
			Layout.GetLayoutItemByIndex(index)?.OnDeselected(fireEvent: false);
		}
	}

	private bool CanExecuteChange(TrapDefenseBuildingDevelopItemData data)
	{
		if (data == Data.CurSelectedData)
		{
			return false;
		}
		return true;
	}

	private void OnPointerDown(TrapDefenseBuildingDevelopTypeGridItem item, TrapDefenseBuildingDevelopItemData data)
	{
		if (OnPointerDownCb != null)
		{
			OnPointerDownCb(item, data);
		}
	}

	private void OnPointerUp(TrapDefenseBuildingDevelopTypeGridItem item, TrapDefenseBuildingDevelopItemData data)
	{
		if (OnPointerUpCb != null)
		{
			OnPointerUpCb(item, data);
		}
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length == 0)
		{
			return null;
		}
		string text = configParams[0];
		if (text == "MachineGrid")
		{
			if (configParams.Length < 3)
			{
				return null;
			}
			if (!int.TryParse(configParams[2], out var result) || result < 0 || result >= DataList.Count)
			{
				return null;
			}
			UUIItem itemByIndex = Layout.GetItemByIndex(result);
			if (itemByIndex == null)
			{
				return null;
			}
			return new UUIItem[2] { itemByIndex, itemByIndex };
		}
		if (text == "FirstLevelTwoGrid")
		{
			int num = DataList.FindIndex((TrapDefenseBuildingDevelopItemData data) => data.GetLevel() == 2);
			if (num >= 0)
			{
				UUIItem val = Layout?.GetItemByIndex(num);
				if (val == null)
				{
					return null;
				}
				return new UUIItem[2] { val, val };
			}
		}
		return null;
	}
}
