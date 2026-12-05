using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.InstanceDungeon;

public class DifficultUnlockTipView : UiViewBase
{
	private class EComponents
	{
		public const int UnLockText = 0;
	}

	public DifficultUnlockTipView(UiViewInfo info)
		: base(info)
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
		DifficultUnlockTipsData data = OpenParam as DifficultUnlockTipsData;
		Refresh(data);
	}

	private void Refresh(DifficultUnlockTipsData data)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(0), data.Text, data.Params);
	}

	protected override void OnAfterPlayStartSequence()
	{
		CloseMe();
	}
}
