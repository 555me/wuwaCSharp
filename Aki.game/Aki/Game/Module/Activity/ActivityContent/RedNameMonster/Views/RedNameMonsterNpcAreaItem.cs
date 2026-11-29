using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.Util.Layout;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace Aki.Game.Module.Activity.ActivityContent.RedNameMonster.Views;

public class RedNameMonsterNpcAreaItem : UiPanelBase
{
	private enum EComponents
	{
		TogTab,
		PnlInfo,
		ItemInfo
	}

	private int AreaId;

	private Action<int, bool>? OnExpandAreaItem;

	private Action<int, bool>? OnSelectMonsterItem;

	private RedNameMonsterNpcAreaTabItem? AreaTabItem;

	private GenericLayoutNew<RedNameMonsterNpcItem>? TabLayout;

	private UUIInturnAnimController? InfoAnimController;

	public RedNameMonsterNpcAreaItem(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	private void PlayInfoAnim()
	{
		UUIInturnAnimController? infoAnimController = InfoAnimController;
		if (infoAnimController != null)
		{
			infoAnimController.Play("", -1, false);
		}
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIGridLayout));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	public void DataInit(int areaId, Action<int, bool> onSelectMonsterItem, Action<int, bool> onExpandAreaItem)
	{
		AreaId = areaId;
		OnSelectMonsterItem = onSelectMonsterItem;
		OnExpandAreaItem = onExpandAreaItem;
		CreateAreaTabItem();
		CreateTabLayout();
		CreatePnlAnimController();
		RefreshList();
		SetExpanded(expand: false);
	}

	public int GetAreaId()
	{
		return AreaId;
	}

	public void SyncSelection(int selectedMonsterId)
	{
		if (TabLayout == null)
		{
			return;
		}
		foreach (RedNameMonsterNpcItem layoutItem in TabLayout.GetLayoutItemList())
		{
			layoutItem.SetChecked(layoutItem.GetMonsterId() == selectedMonsterId);
		}
	}

	private void RefreshList()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<RedNameMonster> allMonsterConfig = RedNameMonsterConfig.Instance.GetAllMonsterConfig();
		List<int> list = new List<int>();
		foreach (RedNameMonster item in allMonsterConfig)
		{
			RedNameMonster current = item;
			if (current.AreaId == AreaId)
			{
				list.Add(current.Id);
			}
		}
		TabLayout?.RebuildLayoutByDataNew(list);
	}

	private void CreateAreaTabItem()
	{
		UUIItem item = GetItem(0);
		if (item != null)
		{
			if (AreaTabItem == null)
			{
				AreaTabItem = new RedNameMonsterNpcAreaTabItem(item);
			}
			AreaTabItem.DataInit(AreaId, OnToggleInfo);
		}
	}

	private void CreateTabLayout()
	{
		UUIItem item = GetItem(2);
		UUIGridLayout gridLayout = GetGridLayout(1);
		if (TabLayout == null)
		{
			TabLayout = new GenericLayoutNew<RedNameMonsterNpcItem>((UUILayoutBase)(object)gridLayout, OnCreateTab, item);
		}
		if (item != null)
		{
			item.SetUIActive(false);
		}
	}

	private void CreatePnlAnimController()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		UUIGridLayout gridLayout = GetGridLayout(1);
		if (InfoAnimController == null)
		{
			object obj;
			if (gridLayout == null)
			{
				obj = null;
			}
			else
			{
				AActor owner = ((UActorComponent)gridLayout).GetOwner();
				obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIInturnAnimController.StaticClass())) : null);
			}
			InfoAnimController = (UUIInturnAnimController?)((obj is UUIInturnAnimController) ? obj : null);
		}
	}

	public void SetExpanded(bool expand)
	{
		AreaTabItem?.SetExpanded(expand);
		SetInfoPanelActive(expand);
	}

	private void SetInfoPanelActive(bool active)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		UUIGridLayout? gridLayout = GetGridLayout(1);
		if (gridLayout != null)
		{
			UUIItem val = ((ULGUIBehaviour)gridLayout).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(active);
			}
		}
	}

	private ILayoutItem<RedNameMonsterNpcItem>? OnCreateTab(object rawData, UUIItem uiItem, int index)
	{
		int num = (int)rawData;
		int recommendedMonsterId = RedNameMonsterUtil.GetRecommendedMonsterId();
		RedNameMonsterNpcItem redNameMonsterNpcItem = new RedNameMonsterNpcItem();
		redNameMonsterNpcItem.CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
		redNameMonsterNpcItem.DataInit(num, num == recommendedMonsterId, OnSelectMonsterTab);
		return new LayoutItem<RedNameMonsterNpcItem>
		{
			Key = index,
			Value = redNameMonsterNpcItem
		};
	}

	private void OnSelectMonsterTab(int monsterId, bool selected)
	{
		OnSelectMonsterItem?.Invoke(monsterId, selected);
	}

	private void OnToggleInfo(bool expand)
	{
		SetInfoPanelActive(expand);
		if (expand)
		{
			PlayInfoAnim();
		}
		OnExpandAreaItem?.Invoke(AreaId, expand);
	}
}
