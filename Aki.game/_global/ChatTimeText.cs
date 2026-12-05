using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ChatTimeText : UiPanelBase
{
	private class EChildType
	{
		public const int TimeText = 0;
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

	public void Refresh(double timeStamp)
	{
		UUIText? text = GetText(0);
		string text2 = TimeUtil.Instance.DateFormatString(timeStamp);
		text.SetText(text2, true);
	}
}
