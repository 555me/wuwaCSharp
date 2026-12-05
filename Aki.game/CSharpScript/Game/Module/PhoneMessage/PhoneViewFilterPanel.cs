using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhoneMessage;

internal class PhoneViewFilterPanel(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private GenericLayout<PanelFilter, int>? FilterLayout;

	private HashSet<int> TempSelectedFilterIdSet = new HashSet<int>();

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIButtonComponent)),
			(2, typeof(UUIVerticalLayout)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(0, new Action(OnBtnResetClick)),
			(1, new Action(OnBtnConfirmClick))
		};
	}

	protected override void OnStart()
	{
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		TempSelectedFilterIdSet = new HashSet<int>();
		foreach (int item in PhoneMsgModel.Instance.SelectedFilterIdSet)
		{
			TempSelectedFilterIdSet.Add(item);
		}
		UUIVerticalLayout verticalLayout = GetVerticalLayout(2);
		if (verticalLayout != null)
		{
			FilterLayout = new GenericLayout<PanelFilter, int>((UUILayoutBase)(object)verticalLayout, CreateFilterItem);
		}
		IEnumerable<ChatFilterType> allChatFilterTypeConfigList = PhoneMsgConfig.Instance.GetAllChatFilterTypeConfigList();
		if (allChatFilterTypeConfigList == null)
		{
			return;
		}
		List<int> list = new List<int>();
		foreach (ChatFilterType item2 in allChatFilterTypeConfigList)
		{
			ChatFilterType current2 = item2;
			list.Add(current2.Id);
		}
		FilterLayout?.RefreshByDataAsync(list);
	}

	private PanelFilter CreateFilterItem()
	{
		PanelFilter panelFilter = new PanelFilter();
		panelFilter.SetOnFilterTogItemClick(OnFilterTogItemClick);
		panelFilter.SetIsFilterSelected(CheckIsTempFilterSelected);
		return panelFilter;
	}

	private bool CheckIsTempFilterSelected(int filterId)
	{
		return TempSelectedFilterIdSet.Contains(filterId);
	}

	private void OnBtnResetClick()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		TempSelectedFilterIdSet.Clear();
		PhoneMsgModel.Instance.ClearSelectedFilterIdSet();
		IEnumerable<ChatFilterType> allChatFilterTypeConfigList = PhoneMsgConfig.Instance.GetAllChatFilterTypeConfigList();
		if (allChatFilterTypeConfigList == null)
		{
			return;
		}
		List<int> list = new List<int>();
		foreach (ChatFilterType item in allChatFilterTypeConfigList)
		{
			ChatFilterType current = item;
			list.Add(current.Id);
		}
		FilterLayout?.RefreshByDataAsync(list);
	}

	private void OnBtnConfirmClick()
	{
		PhoneMsgModel.Instance.SetSelectedFilterIdSet(TempSelectedFilterIdSet);
		CloseMe();
	}

	private void OnFilterTogItemClick(int filterId, bool isSelected)
	{
		if (isSelected)
		{
			TempSelectedFilterIdSet.Add(filterId);
		}
		else
		{
			TempSelectedFilterIdSet.Remove(filterId);
		}
	}
}
