using System;
using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RhythmShip.View;

public class RhythmShipSetItemSlider : SyncGridProxyAbstract<RhythmShipSetData>
{
	public Action<int>? OnSliderValueChangeCallBack;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUISliderComponent)),
			(2, typeof(UUIText))
		};
	}

	protected override void OnStart()
	{
		UUISliderComponent? slider = GetSlider(1);
		slider.SetMinValue(-150f, true, true);
		slider.SetMaxValue(150f, true, true);
		slider.OnValueChangeCb.Bind((Action<float>)OnSliderValueChange);
		slider.SetValue((float)RhythmShipModel.Instance.LocalCalibrationValue, true);
		GetText(2).SetText(RhythmShipModel.Instance.LocalCalibrationValue.ToString(), true);
	}

	private void OnSliderValueChange(float value)
	{
		int obj = (int)Math.Floor(value);
		OnSliderValueChangeCallBack?.Invoke(obj);
		GetText(2).SetText(obj.ToString(), true);
	}

	public override void Refresh(RhythmShipSetData data)
	{
		GetSlider(1).SetValue((float)RhythmShipModel.Instance.LocalCalibrationValue, true);
		GetText(2).SetText(RhythmShipModel.Instance.LocalCalibrationValue.ToString(), true);
		LguiUtil.Instance.SetLocalTextNew(GetText(0), data.Text);
	}
}
