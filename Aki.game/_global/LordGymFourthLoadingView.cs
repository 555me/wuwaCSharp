using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class LordGymFourthLoadingView : LoadingViewBase
{
	private class EComponent
	{
		public const int ArtTextProgressNum = 0;
	}

	public LordGymFourthLoadingView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUIArtText)) };
	}

	protected override void UpdateProgressRate(float rate)
	{
	}

	protected override void UpdateProgressValue(float value)
	{
		SetTextProgressValue(0, value);
	}

	protected override void SetTextProgressValue(int textKey, float value, string suffix = "")
	{
		int num = (int)MathF.Round(value);
		GetArtText(textKey).SetText(num + "%");
	}

	protected override void OnLevelSequencePlayerBandStateChange(bool state)
	{
		PlaySequence("Start");
	}
}
