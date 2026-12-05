using System;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RhythmShip.View;

public class RhythmShipSetItemSliderData : MultiTemplateGridDataBase<RhythmShipSetData, RhythmShipSetItemSlider>
{
	public Action<int>? OnSliderValueChangeCallBack;

	public RhythmShipSetItemSliderData(RhythmShipSetData data)
	{
		Data = data;
	}

	public override int GetTemplateIndex()
	{
		return 2;
	}

	public override RhythmShipSetItemSlider CreateProxy()
	{
		return new RhythmShipSetItemSlider
		{
			OnSliderValueChangeCallBack = OnSliderValueChangeCallBack
		};
	}
}
