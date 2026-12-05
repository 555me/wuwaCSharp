using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class RoguelikeUnlockTips : UiViewBase
{
	private class EComponents
	{
		public const int UnLockText = 0;
	}

	public RoguelikeUnlockTips(UiViewInfo viewInfo)
		: base(viewInfo)
	{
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

	protected override void OnBeforeShow()
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(0), "LordGymUnLock", new _003C_003Ez__ReadOnlySingleElementList<object>(OpenParam as string));
	}

	protected override void OnAfterPlayStartSequence()
	{
		CloseMe();
	}
}
