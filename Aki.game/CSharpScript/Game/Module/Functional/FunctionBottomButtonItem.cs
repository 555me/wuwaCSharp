using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Functional;

public class FunctionBottomButtonItem : UiPanelBase
{
	private class ECompDefine
	{
		public const int RedDot = 0;
	}

	private readonly ERedDotName RedDotName;

	public FunctionBottomButtonItem(UUIItem uiItem, ERedDotName redDotName)
	{
		RedDotName = redDotName;
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	public void BindRedDot()
	{
		UUIItem item = GetItem(0);
		RedDotController.Instance.BindRedDot(RedDotName, item);
	}

	public void UnBindRedDot()
	{
		UUIItem item = GetItem(0);
		RedDotController.Instance.UnBindGivenUi(RedDotName, item);
	}
}
