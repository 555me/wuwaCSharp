using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Giant.View;

public class GiantQuestGuideItem : UiPanelBase, IGridProxy<IGiantQuestGuideData>
{
	private IGiantQuestGuideData? CurrentData;

	public Action<int>? OnHoverCallBack;

	private GenericLayout<CommonItemSmallItemGrid, TItem>? IconLayout;

	public IScrollViewDelegate<IGridProxy<IGiantQuestGuideData>, IGiantQuestGuideData>? ScrollViewDelegate { get; set; }

	public int GridIndex { get; set; }

	public int DisplayIndex { get; set; }

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (3, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action(OnClickGoto));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.CanExecuteChange.Bind((Func<bool>)(() => false));
		}
		UUIExtendToggle? extendToggle2 = GetExtendToggle(0);
		if (extendToggle2 != null)
		{
			extendToggle2.OnHover.Add((Action)OnPointEnter);
		}
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(2);
		object obj;
		if (scrollViewWithScrollbar == null)
		{
			obj = null;
		}
		else
		{
			AUIBaseActor content = ((UUIScrollViewComponent)scrollViewWithScrollbar).GetContent();
			obj = ((content != null) ? ((AActor)content).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUILayoutBase.StaticClass())) : null);
		}
		UUILayoutBase val = (UUILayoutBase)((obj is UUILayoutBase) ? obj : null);
		if (val != null)
		{
			IconLayout = new GenericLayout<CommonItemSmallItemGrid, TItem>(val, () => new CommonItemSmallItemGrid());
		}
	}

	public void Refresh(IGiantQuestGuideData data, bool isSelected, int gridIndex)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		CurrentData = data;
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.SetText(data.DescText, true);
		}
		bool flag = data.State == EGiantQuestGuideState.Done;
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(2);
		if (scrollViewWithScrollbar != null)
		{
			UUIItem val = ((ULGUIBehaviour)scrollViewWithScrollbar).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(!flag);
			}
		}
		RefreshIcons(flag ? new List<IGiantQuestGuideItemInfo>() : data.Items);
		RefreshState(data);
	}

	private void RefreshIcons(List<IGiantQuestGuideItemInfo> items)
	{
		if (IconLayout == null)
		{
			return;
		}
		List<TItem> list = new List<TItem>();
		foreach (IGiantQuestGuideItemInfo item in items)
		{
			list.Add(new TItem(new InventoryDefine.GetItemData(item.ItemId, 0), item.Count));
		}
		IconLayout.RefreshByData(list);
	}

	private void RefreshState(IGiantQuestGuideData data)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		bool flag = data.State == EGiantQuestGuideState.Locked;
		bool flag2 = data.State == EGiantQuestGuideState.Done;
		bool flag3 = data.State == EGiantQuestGuideState.CanGoto;
		UUIText? text = GetText(5);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(flag);
		}
		if (flag)
		{
			UUIText? text2 = GetText(5);
			if (text2 != null)
			{
				text2.SetText(data.LockedText, true);
			}
		}
		UUIButtonComponent? button = GetButton(4);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(flag3 && data.HasSkip);
			}
		}
		UUIItem? item = GetItem(6);
		if (item != null)
		{
			item.SetUIActive(flag2);
		}
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)(flag2 ? 2 : 0), false, false, false);
		}
		UUIItem? item2 = GetItem(7);
		if (item2 != null)
		{
			item2.SetUIActive(data.HasNew);
		}
	}

	public void Clear()
	{
	}

	protected override void OnBeforeDestroy()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.OnHover.Remove((Action)OnPointEnter);
		}
	}

	public void OnSelected(bool fireEvent)
	{
	}

	public void OnDeselected(bool fireEvent)
	{
	}

	public object GetKey(IGiantQuestGuideData data, int gridIndex)
	{
		return data.AccessId;
	}

	private void OnPointEnter()
	{
		OnHoverCallBack?.Invoke(GridIndex);
	}

	private void OnClickGoto()
	{
		if (CurrentData != null)
		{
			CurrentData.OnGoto(CurrentData);
		}
	}
}
