using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class BabelTowerTeamSelectPanel : UiPanelBase
{
	private class EComp
	{
		public const int TeamScrollView = 0;

		public const int EmptyState = 1;
	}

	public Action<FormationData>? OnTeamSelect;

	private GenericScrollViewNew<BabelTowerPreTeamItem, FormationData>? TeamScroll;

	private List<FormationData> TeamList = new List<FormationData>();

	private UUIItem? EmptyStateItem;

	private int SelectedTeamIndex = -1;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		TeamScroll = new GenericScrollViewNew<BabelTowerPreTeamItem, FormationData>(GetScrollViewWithScrollbar(0), CreateTeamItem);
		UUIItem item = GetItem(1);
		if (item != null)
		{
			EmptyStateItem = item;
			EmptyStateItem.SetUIActive(false);
		}
	}

	public void RefreshTeamList()
	{
		SelectedTeamIndex = -1;
		TeamList = BabelTowerModel.Instance.GetPresetTeamList();
		TeamScroll?.RefreshByData(TeamList, () =>
		{
			UpdateAllSelection();
		}, playGridAnim: true);
		UUIItem? emptyStateItem = EmptyStateItem;
		if (emptyStateItem != null)
		{
			emptyStateItem.SetUIActive(TeamList.Count <= 0);
		}
	}

	private BabelTowerPreTeamItem CreateTeamItem()
	{
		return new BabelTowerPreTeamItem
		{
			OnClickCallback = (FormationData formationData, int index) =>
			{
				SelectedTeamIndex = index;
				UpdateAllSelection();
				OnTeamSelect?.Invoke(formationData);
			}
		};
	}

	private void UpdateAllSelection()
	{
		List<BabelTowerPreTeamItem> list = TeamScroll?.GetScrollItemList();
		if (list != null)
		{
			for (int i = 0; i < list.Count; i++)
			{
				BabelTowerPreTeamItem babelTowerPreTeamItem = list[i];
				bool selected = i == SelectedTeamIndex;
				babelTowerPreTeamItem.ForceSetSelected(selected);
			}
		}
	}
}
