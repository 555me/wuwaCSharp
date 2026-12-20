using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public sealed class DiceGameRollResultView : UiViewBase
{
	private enum EComponents
	{
		FarkleResultRoot,
		HotDiceResultRoot
	}

	private bool AudioPlayed;

	protected override float? ViewSequencePlayRate => DiceGameMatchModel.Instance.PlaybackSpeed;

	public DiceGameRollResultView(UiViewInfo viewInfo)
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
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnBeforeShow()
	{
		base.OnBeforeShow();
		object openParam = OpenParam;
		bool flag = openParam is bool && (bool)openParam;
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(!flag);
		}
		UUIItem? item2 = GetItem(1);
		if (item2 != null)
		{
			item2.SetUIActive(flag);
		}
		if (!AudioPlayed)
		{
			AudioPlayed = true;
			string text = (flag ? "play_ui_dice_result_combo" : "play_ui_dice_result_farkle");
			AudioSystem.Instance.PostEvent(text);
		}
	}

	protected override void OnBeforeHide()
	{
		if (LastHide)
		{
			AudioPlayed = false;
		}
	}

	protected override void OnBeforeDestroy()
	{
		AudioPlayed = false;
	}
}
