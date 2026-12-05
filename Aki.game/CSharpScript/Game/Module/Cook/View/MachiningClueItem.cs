using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Cook.View;

public class MachiningClueItem : UiPanelBase
{
	public MachiningClueItem(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public void Update(bool isUnlock, string contentText)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		((UUIItem)GetSprite(0)).SetUIActive(isUnlock);
		GetText(1).SetText(contentText, true);
		if (isUnlock)
		{
			((UUIItem)GetText(1)).SetColor(FColor.FromHex("aa9b6a"));
		}
		else
		{
			((UUIItem)GetText(1)).SetColor(FColor.FromHex("ece5d8"));
		}
	}
}
