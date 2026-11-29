using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class RacingBetsLegMatchTabItem : UiPanelBase
{
	private enum EComponent
	{
		MatchNameText,
		TimeIntervalText
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText))
		};
	}

	public void RefreshUi(RacingBetsLegMatchData? legMatchData)
	{
		if (legMatchData == null)
		{
			SetActive(visibility: false);
			return;
		}
		UUIText? text = GetText(0);
		if (text != null)
		{
			text.ShowTextNew(legMatchData.Name);
		}
		DateTime dateTime = DateTimeOffset.FromUnixTimeMilliseconds((long)legMatchData.MatchStartTime).DateTime;
		UUIText? text2 = GetText(1);
		if (text2 != null)
		{
			text2.SetText(TimeUtil.Instance.DateFormat3(dateTime), true);
		}
	}
}
