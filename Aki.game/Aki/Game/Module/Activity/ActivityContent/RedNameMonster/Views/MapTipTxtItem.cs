using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace Aki.Game.Module.Activity.ActivityContent.RedNameMonster.Views;

internal class MapTipTxtItem : UiPanelBase
{
	private enum EComponents
	{
		TxtTitle,
		TxtContent
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public void SetData(string titleKey, string contentKey)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(0), titleKey);
		LguiUtil.Instance.SetLocalTextNew(GetText(1), contentKey);
	}
}
