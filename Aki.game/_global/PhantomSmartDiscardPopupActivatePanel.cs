using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class PhantomSmartDiscardPopupActivatePanel : UiPanelBase
{
	private enum EPanel
	{
		SpriteLock,
		TxtActivate,
		BtnFunctionA
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		string text = (FunctionModel.Instance.IsOpen(10096) ? "PrefabTextItem_18455432_Text" : "PhantomManagementLocked_Tips");
		UUIText? text2 = GetText(1);
		if (text2 != null)
		{
			text2.ShowTextNew(text);
		}
	}
}
