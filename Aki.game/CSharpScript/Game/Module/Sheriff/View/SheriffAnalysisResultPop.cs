using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Sheriff.View;

public class SheriffAnalysisResultPop : UiViewBase
{
	private static class EDefine
	{
		public const int PanelSuccess = 0;

		public const int PanelFailure = 1;
	}

	public SheriffAnalysisResultPop(UiViewInfo viewInfo)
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
		BtnBindInfo = new List<(int, Delegate)>();
	}

	protected override void OnStart()
	{
		bool flag = (bool)OpenParam;
		GetItem(0).SetUIActive(flag);
		GetItem(1).SetUIActive(!flag);
	}

	protected override void OnFinishShow()
	{
		CloseMe();
	}
}
