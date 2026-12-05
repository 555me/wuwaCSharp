using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class GolemHackingResultPop : UiViewBase
{
	private enum EDefine
	{
		Txt
	}

	protected Action? CloseCallback;

	protected bool IsSuccess;

	public GolemHackingResultPop(UiViewInfo info)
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

	protected override void OnStart()
	{
		GolemHackingResultInfo golemHackingResultInfo = (GolemHackingResultInfo)OpenParam;
		CloseCallback = golemHackingResultInfo.CloseCallback;
		IsSuccess = golemHackingResultInfo.IsSuccess;
		string startSequenceName = (IsSuccess ? "Success" : "Fail");
		UiViewSequence.StartSequenceName = startSequenceName;
		UUIText? text = GetText(0);
		if (text != null)
		{
			text.ShowTextNew(IsSuccess ? "IntrusionProtocol_SucceedTips" : "IntrusionProtocol_FailTips");
		}
	}

	protected override void OnFinishShow()
	{
		CloseMe((bool _) =>
		{
			CloseCallback?.Invoke();
		});
	}
}
