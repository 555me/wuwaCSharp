using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Cook.View;

public class MachiningClueExItem : UiPanelBase
{
	public MachiningClueExItem(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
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
		span[num2] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public void Update(bool isUnlock, string contentText)
	{
		((UUIItem)GetSprite(0)).SetUIActive(isUnlock);
		((UUIItem)GetText(2)).SetUIActive(isUnlock);
		((UUIItem)GetText(1)).SetUIActive(!isUnlock);
		if (isUnlock)
		{
			GetText(2).SetText(contentText, true);
		}
		else
		{
			GetText(1).SetText(contentText, true);
		}
	}
}
