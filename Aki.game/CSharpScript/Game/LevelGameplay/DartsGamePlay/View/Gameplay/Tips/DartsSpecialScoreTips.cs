using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Presentation;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.View.Gameplay.Tips;

public class DartsSpecialScoreTips : UiPanelBase
{
	private enum EComponent
	{
		Root,
		Title,
		Score
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public DartsPresentationTask Play(EDartsSide side, int total, EDartsSpecialTurnScore type)
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(type != EDartsSpecialTurnScore.None);
		}
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.SetText(type switch
			{
				EDartsSpecialTurnScore.LowTon => "LOW TON", 
				EDartsSpecialTurnScore.HatTrick => "HAT TRICK", 
				_ => "", 
			}, true);
		}
		UUIText? text2 = GetText(2);
		if (text2 != null)
		{
			text2.SetText($"{total}", true);
		}
		DartsPresentationTask dartsPresentationTask = new DartsPresentationTask();
		dartsPresentationTask.TryComplete(EDartsPresentationCompletionReason.ResourceMissing);
		return dartsPresentationTask;
	}

	public void HideFeedback()
	{
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(false);
		}
	}
}
