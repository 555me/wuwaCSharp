using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace Aki.Game.Module.Activity.ActivityContent.RedNameMonster.Views;

public class RedNameMonsterBuffTipsItem : UiPanelBase
{
	private enum EComponents
	{
		TxtTitle = 1,
		TxtDescription = 2,
		PnlHaveTitle = 3,
		PnlNoTitle = 4,
		ItemTagNew = 5,
		PnlClockIcon = 7,
		TxtNew = 8,
		PnlCheck = 9,
		PnlInvalid = 10,
		PnlInvalidLine = 11
	}

	private UiSequencePlayer? SequencePlayer;

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		SequencePlayer = new UiSequencePlayer(RootItem);
	}

	public void PlayStartSequence()
	{
		SequencePlayer?.PlaySequence("Start");
	}

	public void Refresh(string buffName, string buffDescription)
	{
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		UUIItem? item2 = GetItem(4);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		UUIItem? item3 = GetItem(5);
		if (item3 != null)
		{
			item3.SetUIActive(true);
		}
		UUIItem? item4 = GetItem(7);
		if (item4 != null)
		{
			item4.SetUIActive(true);
		}
		UUIItem? item5 = GetItem(9);
		if (item5 != null)
		{
			item5.SetUIActive(true);
		}
		UUIItem? item6 = GetItem(10);
		if (item6 != null)
		{
			item6.SetUIActive(false);
		}
		UUIItem? item7 = GetItem(11);
		if (item7 != null)
		{
			item7.SetUIActive(false);
		}
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.ShowTextNew(buffName);
		}
		UUIText? text2 = GetText(2);
		if (text2 != null)
		{
			text2.ShowTextNew(buffDescription);
		}
		UUIText? text3 = GetText(8);
		if (text3 != null)
		{
			text3.ShowTextNew("Morale_title_25");
		}
	}

	protected override void OnBeforeDestroy()
	{
		SequencePlayer?.Clear();
		SequencePlayer = null;
	}
}
