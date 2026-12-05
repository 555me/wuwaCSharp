using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class QteTipItem : UiPanelBase
{
	private enum EChildType
	{
		TxtTip
	}

	private string Tip = string.Empty;

	public void Init(UUIItem rootItem)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		CreateThenShowByResourceIdAsync("UiItem_QteTips", rootItem);
	}

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		if (!string.IsNullOrEmpty(Tip))
		{
			Refresh(Tip);
		}
	}

	public void Refresh(string tip)
	{
		Tip = tip;
		if (!InAsyncLoading())
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(0), tip);
		}
	}
}
