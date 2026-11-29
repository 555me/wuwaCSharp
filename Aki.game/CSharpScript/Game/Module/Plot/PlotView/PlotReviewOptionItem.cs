using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.PlotView;

public class PlotReviewOptionItem : UiPanelBase
{
	private static class EPlotReviewOptionItemComponent
	{
		public const int NameText = 0;

		public const int ContentText = 1;
	}

	protected int Index = -1;

	private PlotReviewOptionItemData? Data;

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
		LguiUtil.Instance.SetLocalTextNew(GetText(0), "PlotReview_2");
		ITermExplanationRegistryParam param = new TermExplanationRegistryParam
		{
			UiText = GetText(1),
			ViewType = ETermExplanationViewType.Center,
			Group = ETermExplanationGroup.PlotReview,
			ReportType = ETermExplanationReportType.PlotReview
		};
		TermExplanationController.Instance.RegisterTextHyperlinkByParam(param);
	}

	protected override void OnBeforeHide()
	{
		TermExplanationController.Instance.UnRegisterTextHyperlink(GetText(1));
	}

	public void Update(PlotReviewOptionItemData data, int index)
	{
		Data = data;
		Index = index;
		Refresh();
	}

	public void Refresh()
	{
		ITalkItem talkItem = Data.TalkItem;
		if (talkItem == null)
		{
			return;
		}
		List<ITalkOption> options = talkItem.Options;
		if (options != null)
		{
			int optionIndex = Data.OptionIndex;
			if (optionIndex >= 0)
			{
				ITalkOption val = options[optionIndex];
				string flowConfigLocalText = PublicUtil.Instance.GetFlowConfigLocalText(val.TidTalkOption);
				flowConfigLocalText = PlotModel.Instance.PlotTextReplacer.Replace(flowConfigLocalText);
				GetText(1).SetText(flowConfigLocalText, true);
			}
		}
	}
}
