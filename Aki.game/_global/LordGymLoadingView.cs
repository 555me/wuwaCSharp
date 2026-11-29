using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class LordGymLoadingView : LoadingViewBase
{
	private class EComponent
	{
		public const int ProgressText = 0;
	}

	public LordGymLoadingView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUIArtText)) };
	}

	protected override void OnStart()
	{
		base.OnStart();
		AudioSystem.Instance.PostEvent("play_ui_daoguan_3_0_loading_percent");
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
		GetArtText(textKey).SetText(num.ToString());
	}
}
