using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

namespace CSharpScript.Game.Ui;

public class MobileSwitchInputView : UiViewBase
{
	private class EComponentDefine
	{
		public const int MobileTex = 0;

		public const int GamepadTex = 1;
	}

	public MobileSwitchInputView(UiViewInfo viewInfo)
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

	protected override void OnStart()
	{
		bool flag = (bool)OpenParam;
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
	}

	protected override void OnAfterPlayStartSequence()
	{
		CloseMe(MobileSwitchInputController.Instance.ReOpenBattleView);
	}
}
