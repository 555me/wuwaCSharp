using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.Plot;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class HandBookQuestPlotOption : UiPanelBase
{
	public UUIExtendToggle? Toggle;

	private int TalkItemId = -1;

	private int PlotId = -1;

	private int OptionIndex;

	private TSelectedOpenCallback? OnClickToggleBack;

	private HandBookDefine HandBookDefine = new HandBookDefine();

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIExtendToggle)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		Toggle = GetExtendToggle(1);
		UUIExtendToggle? toggle = Toggle;
		if (toggle != null)
		{
			toggle.OnStateChange.Add((Action<EToggleState>)OnToggleClick);
		}
	}

	public void RefreshByOption(ITalkOption option, int plotId, int talkItemId, int index, bool isChoseOption)
	{
		PlotId = plotId;
		TalkItemId = talkItemId;
		OptionIndex = index;
		string flowConfigLocalText = PublicUtil.Instance.GetFlowConfigLocalText(option.TidTalkOption);
		string text = PlotModel.Instance.PlotTextReplacer.Replace(flowConfigLocalText);
		UUIText? text2 = GetText(0);
		if (text2 != null)
		{
			text2.SetText(text, true);
		}
		SetToggleState((EToggleState)(isChoseOption ? 1 : 0));
		SelectShow(isChoseOption);
	}

	public void SetToggleState(EToggleState state)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? toggle = Toggle;
		if (toggle != null)
		{
			toggle.SetToggleStateForce(state, false, false, false);
		}
	}

	public void SelectShow(bool isSelect)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		if (isSelect)
		{
			UUIText? text = GetText(0);
			if (text != null)
			{
				((UUIItem)text).SetColor(HandBookDefine.selectColor);
			}
			UUIItem? item = GetItem(2);
			if (item != null)
			{
				item.SetAlpha(1f);
			}
			UUIItem? item2 = GetItem(3);
			if (item2 != null)
			{
				item2.SetAlpha(1f);
			}
		}
		else
		{
			UUIText? text2 = GetText(0);
			if (text2 != null)
			{
				((UUIItem)text2).SetColor(HandBookDefine.noSelectColor);
			}
			UUIItem? item3 = GetItem(2);
			if (item3 != null)
			{
				item3.SetAlpha(0f);
			}
			UUIItem? item4 = GetItem(3);
			if (item4 != null)
			{
				item4.SetAlpha(0f);
			}
		}
	}

	public void BindClickToggleBack(TSelectedOpenCallback onClickToggle)
	{
		OnClickToggleBack = onClickToggle;
	}

	private void OnToggleClick(EToggleState state)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Invalid comparison between Unknown and I4
		if (OnClickToggleBack != null && (int)state == 1)
		{
			OnClickToggleBack(PlotId, TalkItemId, OptionIndex, Toggle);
		}
	}
}
