using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.BossPiling.View;

public class BossPilingBuffCountPanel : UiPanelBase
{
	private enum ECount
	{
		Title,
		TxtOld,
		PanelArrow,
		TxtNew
	}

	private LevelSequencePlayer? LevelSequencePlayer;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(GetRootItem());
	}

	public void Refresh(int oldValue, int newValue, long buffId)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		Buff value = ConfigBuffById.GetConfig(buffId, true).Value;
		UUIText? text = GetText(3);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(newValue < value.StackLimitCount);
		}
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(newValue < value.StackLimitCount);
		}
		if (newValue >= value.StackLimitCount)
		{
			UUIText? text2 = GetText(1);
			if (text2 != null)
			{
				text2.SetText($"{newValue} (MAX)", true);
			}
			return;
		}
		UUIText? text3 = GetText(1);
		if (text3 != null)
		{
			text3.SetText($"{oldValue}", true);
		}
		UUIText? text4 = GetText(3);
		if (text4 != null)
		{
			text4.SetText($"{newValue}", true);
		}
	}

	public void PlaySequence(float rate)
	{
		LevelSequencePlayer?.PlayLevelSequenceByName("Start", blockClick: false, rate);
	}
}
