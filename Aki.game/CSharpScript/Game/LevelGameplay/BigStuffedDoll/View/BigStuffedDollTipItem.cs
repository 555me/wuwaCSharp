using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.BigStuffedDoll.View;

public class BigStuffedDollTipItem : UiPanelBase
{
	private class EViewComponent
	{
		public const int TextTip = 0;
	}

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public void ShowTips(string key, int stayTime)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected Obj, but got Unknown
		UUIText text = GetText(0);
		LguiUtil.Instance.SetLocalTextNew(text, key);
		ShowAsync();
		TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			HideAsync();
		}), (float)stayTime, (Stat)null, (string)null, true, 1f);
	}
}
