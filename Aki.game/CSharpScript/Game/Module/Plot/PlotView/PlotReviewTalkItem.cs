using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.PlotView;

public class PlotReviewTalkItem : UiPanelBase
{
	protected int Index = -1;

	private PlotReviewTalkItemData? Data;

	public Action<int>? OnToggleClick;

	public Func<int, bool>? CanToggleChange;

	private bool CanPlayVoice;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUIExtendToggle));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action<EToggleState>(OnToggleClickInternal));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		GetExtendToggle(3).CanExecuteChange.Bind((Func<bool>)CanToggleChangeInternal);
	}

	protected override void OnBeforeDestroy()
	{
		TermExplanationController.Instance.UnRegisterTextHyperlink(GetText(1));
	}

	private void OnToggleClickInternal(EToggleState toggleState)
	{
		OnToggleClick?.Invoke(Index);
	}

	private bool CanToggleChangeInternal()
	{
		if (CanToggleChange == null)
		{
			return true;
		}
		return CanToggleChange(Index);
	}

	public void Update(PlotReviewTalkItemData data, int index)
	{
		UUIText text = GetText(1);
		if (TermExplanationController.Instance.IsUiTextRegistered(text))
		{
			TermExplanationController.Instance.UnRegisterTextHyperlink(text);
		}
		ITermExplanationRegistryParam param = new TermExplanationRegistryParam
		{
			UiText = text,
			ViewType = ETermExplanationViewType.Center,
			Group = ETermExplanationGroup.PlotReview,
			Priority = index,
			ReportType = ETermExplanationReportType.PlotReview
		};
		TermExplanationController.Instance.RegisterTextHyperlinkByParam(param);
		Data = data;
		Index = index;
		Refresh();
	}

	public void Refresh()
	{
		RefreshName();
		RefreshContent();
		RefreshAudio();
	}

	public void RefreshName()
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Invalid comparison between Unknown and I4
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		((UUIItem)GetText(0)).SetUIActive(Data?.ShowSpeakerName ?? true);
		PlotReviewTalkItemData? data = Data;
		if (data != null && !data.ShowSpeakerName)
		{
			return;
		}
		string text = "";
		ITalkItem val = Data?.TalkItem;
		ITalkItemDialog val2 = (ITalkItemDialog)(object)((val is ITalkItemDialog) ? val : null);
		if (val2 != null && ((ITalkItem)val2).Type == (Nullable)0)
		{
			ITalkItemStyle style = val2.Style;
			if (style != null && (int)style.Type == 0)
			{
				text = ConfigMultiTextLang.GetLocalTextNew("PlotReview_3", (string)null);
				goto IL_0132;
			}
		}
		Nullable config = ConfigSpeakerById.GetConfig(((val != null) ? val.WhoId : ((int?)null)).GetValueOrDefault(), true);
		object obj;
		Speaker value;
		if (!config.HasValue)
		{
			obj = null;
		}
		else
		{
			PublicUtil instance = PublicUtil.Instance;
			value = config.Value;
			obj = instance.GetConfigTextByTable(ETableText.SpeakerName, value.Id);
		}
		string text2 = (string)obj;
		object obj2;
		if (!config.HasValue)
		{
			obj2 = null;
		}
		else
		{
			PublicUtil instance2 = PublicUtil.Instance;
			value = config.Value;
			obj2 = instance2.GetConfigTextByTable(ETableText.SpeakerTitle, value.Id);
		}
		string text3 = (string)obj2;
		text = (string.IsNullOrEmpty(text2) ? text3 : text2);
		goto IL_0132;
		IL_0132:
		LguiUtil.Instance.SetLocalTextNew(GetText(0), "PlotReview_1", new _003C_003Ez__ReadOnlySingleElementList<object>(text ?? ""));
	}

	public void RefreshContent()
	{
		string tidTalk = Data.TalkItem.TidTalk;
		if (!string.IsNullOrEmpty(tidTalk))
		{
			string flowConfigLocalText = PublicUtil.Instance.GetFlowConfigLocalText(tidTalk);
			flowConfigLocalText = PlotModel.Instance.PlotTextReplacer.Replace(flowConfigLocalText);
			if (!string.IsNullOrEmpty(flowConfigLocalText))
			{
				GetText(1).SetText(flowConfigLocalText, true);
			}
		}
	}

	public void RefreshAudio()
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		ITalkItem talkItem = Data.TalkItem;
		CanPlayVoice = talkItem.PlayVoice == true;
		((UUIItem)GetSprite(2)).SetUIActive(CanPlayVoice);
		EToggleState toggleState = (EToggleState)(Data.IsPlaying ? 1 : 0);
		SetToggleState(toggleState);
	}

	public void SetToggleState(EToggleState state)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(3).SetToggleState(state, false, false, false);
	}
}
