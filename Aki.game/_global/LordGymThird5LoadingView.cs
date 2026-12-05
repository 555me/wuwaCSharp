using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class LordGymThird5LoadingView : LoadingViewBase
{
	private class EComponent
	{
		public const int ProgressText = 0;

		public const int SizeChangeItem = 3;
	}

	public LordGymThird5LoadingView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(3, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		base.OnStart();
	}

	protected override void UpdateProgressRate(float rate)
	{
	}

	protected override void UpdateProgressValue(float value)
	{
		SetTextProgressValue(0, value);
		ChangeSize(value);
	}

	protected override void SetTextProgressValue(int textKey, float value, string suffix = "")
	{
		int num = (int)MathF.Round(value);
		GetText(textKey).SetText(num + "%", true);
	}

	private void ChangeSize(float value)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(3);
		float num = 0.9f;
		float num2 = 1.1f;
		float num3 = num + (num2 - num) * value / 100f;
		item.SetUIItemScale(new FVector(num3, num3, num3));
	}

	protected override void OnLevelSequencePlayerBandStateChange(bool state)
	{
		PlaySequence("Start");
	}
}
