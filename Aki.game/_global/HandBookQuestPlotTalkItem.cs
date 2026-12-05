using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Plot;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class HandBookQuestPlotTalkItem : UiPanelBase
{
	private bool IsPlayingAudio;

	private Nullable PlotAudio;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIExtendToggle))
		};
		BtnBindInfo = new List<(int, Delegate)> { (3, new Action<EToggleState>(OnPlayToggleClick)) };
	}

	private void OnPlayToggleClick(EToggleState state)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		if (PlotAudio.HasValue)
		{
			if (!IsPlayingAudio)
			{
				HandBookQuestPlotTalkAudioUtil.PlayAudio(PlotAudio.Value, OnAudioPlayEnd);
			}
			else
			{
				HandBookQuestPlotTalkAudioUtil.ClearCurPlayAudio();
			}
			IsPlayingAudio = !IsPlayingAudio;
		}
	}

	public void Refresh(string? nameText, string? constantText, Nullable audio)
	{
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		PlotAudio = audio;
		UUIText? text = GetText(0);
		if (text != null)
		{
			text.SetText(nameText ?? "", true);
		}
		string text2 = PlotModel.Instance.PlotTextReplacer.Replace(constantText);
		UUIText? text3 = GetText(1);
		if (text3 != null)
		{
			text3.SetText(text2 ?? "", true);
		}
		bool havePlot = PlotAudio.HasValue;
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(havePlot);
		}
		UUIExtendToggle? extendToggle = GetExtendToggle(3);
		if (extendToggle != null)
		{
			extendToggle.CanExecuteChange.Bind((Func<bool>)(() => havePlot));
		}
		int isPlayingAudio;
		if (!havePlot)
		{
			isPlayingAudio = 0;
		}
		else
		{
			ref Nullable plotAudio = ref PlotAudio;
			object audioId;
			if (!plotAudio.HasValue)
			{
				audioId = null;
			}
			else
			{
				PlotAudio valueOrDefault = plotAudio.GetValueOrDefault();
				audioId = valueOrDefault.Id;
			}
			isPlayingAudio = (HandBookQuestPlotTalkAudioUtil.IsPlayingAudio((string?)audioId) ? 1 : 0);
		}
		IsPlayingAudio = (byte)isPlayingAudio != 0;
		if (IsPlayingAudio)
		{
			HandBookQuestPlotTalkAudioUtil.ResetPlayEndCallBack(OnAudioPlayEnd);
		}
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)(IsPlayingAudio ? 1 : 0), false, false, false);
		}
	}

	private void OnAudioPlayEnd(string? nextPlayingAudio = null)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		if (nextPlayingAudio != null)
		{
			ref Nullable plotAudio = ref PlotAudio;
			object obj;
			if (!plotAudio.HasValue)
			{
				obj = null;
			}
			else
			{
				PlotAudio valueOrDefault = plotAudio.GetValueOrDefault();
				obj = valueOrDefault.Id;
			}
			if (nextPlayingAudio == (string?)obj)
			{
				return;
			}
		}
		UUIExtendToggle? extendToggle = GetExtendToggle(3);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)0, false, false, false);
		}
		IsPlayingAudio = false;
	}
}
