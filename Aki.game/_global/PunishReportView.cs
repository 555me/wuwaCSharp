using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class PunishReportView : UiViewBase
{
	private static class EViewComponent
	{
		public const int TitleText = 0;

		public const int DescribeText = 1;
	}

	public PunishReportView(UiViewInfo viewInfo)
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
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		UiViewSequence.AddSequenceFinishEvent(UiViewSequence.StartSequenceName, OnStartSequenceEnd);
		object? openParam = OpenParam;
		IPunishReport val = (IPunishReport)((openParam is IPunishReport) ? openParam : null);
		if (val == null)
		{
			return;
		}
		if (!string.IsNullOrEmpty(val.MainText))
		{
			string configTextByKey = PublicUtil.Instance.GetConfigTextByKey(val.MainText);
			UUIText? text = GetText(0);
			if (text != null)
			{
				text.SetText(configTextByKey, true);
			}
		}
		if (!string.IsNullOrEmpty(val.SubText))
		{
			string configTextByKey2 = PublicUtil.Instance.GetConfigTextByKey(val.SubText);
			UUIText? text2 = GetText(1);
			if (text2 != null)
			{
				text2.SetText(configTextByKey2, true);
			}
		}
	}

	private void OnStartSequenceEnd(string _)
	{
		UiViewSequence.RemoveSequenceFinishEvent(UiViewSequence.StartSequenceName, OnStartSequenceEnd);
		CloseMe();
	}
}
