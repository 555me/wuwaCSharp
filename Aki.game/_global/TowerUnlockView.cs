using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class TowerUnlockView : UiViewBase
{
	private enum EChildType
	{
		BtnMask,
		TxtTitle
	}

	private bool CanClick;

	public TowerUnlockView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickedCloseButton));
		BtnBindInfo = list2;
	}

	private void OnClickedCloseButton()
	{
		if (CanClick)
		{
			CloseMe();
		}
	}

	protected override void OnStart()
	{
		int num = (int)OpenParam;
		if (num == 4)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(1), "PrefabTextItem_2260577568_Text");
			return;
		}
		string newTowerDifficultTitle = TowerClimbConfig.Instance.GetNewTowerDifficultTitle(num);
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.SetText(newTowerDifficultTitle, true);
		}
	}

	protected override void OnAfterPlayStartSequence()
	{
		CanClick = true;
	}
}
