using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class WheelTowerTeamSelectPanel : UiPanelBase
{
	public Action<int>? OnTeamSelectCallback;

	private GenericScrollViewNew<WheelTowerTeamSelectItem, int>? ScrollView;

	private readonly List<int> TeamIdList = new List<int>();

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnBtnClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		ScrollView = new GenericScrollViewNew<WheelTowerTeamSelectItem, int>(GetScrollViewWithScrollbar(0), CreateTeamItem);
		int maxFormationId = FormationConfig.Instance.GetMaxFormationId();
		for (int i = 1; i <= maxFormationId; i++)
		{
			TeamIdList.Add(i);
		}
		ScrollView.RefreshByData(TeamIdList);
	}

	public void Refresh()
	{
		int selectedIndex = ScrollView.GetSelectedIndex();
		ScrollView.GetScrollItemByIndex(selectedIndex)?.SetToggleForce(selected: false, skipAnim: true);
		ScrollView.RefreshByData(TeamIdList);
	}

	private WheelTowerTeamSelectItem CreateTeamItem()
	{
		return new WheelTowerTeamSelectItem
		{
			OnToggleClickCallback = OnTeamSelect
		};
	}

	private void OnTeamSelect(int teamId, int index)
	{
		OnTeamSelectCallback?.Invoke(teamId);
		ScrollView?.GetGenericLayout()?.RefreshWithoutDataSync();
		ScrollView?.SelectGridProxy(index);
	}

	private void OnBtnClick()
	{
		FormationController.Instance.OpenFormationView(false);
	}
}
