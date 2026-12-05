using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlHandBookFilterItem : UiPanelBase
{
	private enum EFilterItemComponent
	{
		BtnFilter,
		FilterTipsItem,
		TxtFilterInfo,
		BtnDelete
	}

	public Action? OnClickFilter;

	public Action? OnClickDelete;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickBtnFilter));
		num++;
		span2[num] = (3, new Action(OnClickBtnDelete));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		GetItem(1).SetUIActive(false);
	}

	public void RefreshFilterInfo(IReadOnlyList<int> ids)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		List<string> list = new List<string>(ids.Count);
		foreach (int id in ids)
		{
			Nullable occupationConfigById = DangoBrawlConfig.Instance.GetOccupationConfigById(id);
			if (occupationConfigById.HasValue)
			{
				DangoBrawlOccupation value = occupationConfigById.Value;
				string localTextNew = ConfigMultiTextLang.GetLocalTextNew(value.Name, (string)null);
				if (!string.IsNullOrEmpty(localTextNew))
				{
					list.Add(localTextNew);
				}
			}
		}
		bool flag = list.Count > 0;
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		if (flag)
		{
			UUIText? text = GetText(2);
			if (text != null)
			{
				text.SetText(string.Join(",", list), true);
			}
		}
	}

	private void OnClickBtnFilter()
	{
		OnClickFilter?.Invoke();
	}

	private void OnClickBtnDelete()
	{
		OnClickDelete?.Invoke();
	}
}
