using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.PlotView;

public class SummaryPopView : UiViewBase
{
	private static class EChildComp
	{
		public const int Exit = 0;

		public const int ConfirmButton = 1;

		public const int CancelButton = 2;

		public const int Text = 3;
	}

	private bool Done;

	public SummaryPopView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 3;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(OnConfirm));
		num++;
		span2[num] = (2, new Action(OnCancel));
		num++;
		span2[num] = (0, new Action(OnCancel));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		Done = false;
		SummaryData summaryData = OpenParam as SummaryData;
		UUIText? text = GetText(3);
		if (text != null)
		{
			text.SetText(summaryData?.Text ?? string.Empty, true);
		}
	}

	protected void OnConfirm()
	{
		if (!Done)
		{
			Done = true;
			Action confirmFunc = (OpenParam as SummaryData)?.ConfirmFunc;
			CloseMe((bool _) =>
			{
				confirmFunc?.Invoke();
			});
		}
	}

	protected void OnCancel()
	{
		if (!Done)
		{
			Done = true;
			Action cancelFunc = (OpenParam as SummaryData)?.CancelFunc;
			CloseMe((bool _) =>
			{
				cancelFunc?.Invoke();
			});
		}
	}
}
