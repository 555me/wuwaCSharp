using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class PlotNodeItem : UiPanelBase
{
	private TSelectedCallback? OnCallBack;

	private UUIExtendToggle? ExtendToggle;

	private string TidText = "";

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClickExtendToggle)) };
	}

	protected override void OnStart()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		ExtendToggle = GetExtendToggle(0);
		ExtendToggle.SetToggleState((EToggleState)0, false, false, false);
	}

	private void OnClickExtendToggle(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1 && OnCallBack != null)
		{
			OnCallBack(TidText, ExtendToggle);
		}
	}

	public void BindClickCallback(TSelectedCallback onClickCallback)
	{
		OnCallBack = onClickCallback;
	}

	public void Update(string data, bool isSelect)
	{
		TidText = data;
		string text = PublicUtil.Instance.GetConfigTextByKey(data).Replace("{q_count}", "0").Replace("{q_countMax}", "-");
		UUIText? text2 = GetText(1);
		if (text2 != null)
		{
			text2.SetText(text, true);
		}
		UUIExtendToggle? extendToggle = ExtendToggle;
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)(isSelect ? 1 : 0), false, false, false);
		}
	}

	public string GetTidText()
	{
		return TidText;
	}

	public void SetToggleState(EToggleState state)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = ExtendToggle;
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce(state, false, false, false);
		}
	}

	public UUIExtendToggle GetNodeToggle()
	{
		return ExtendToggle;
	}
}
