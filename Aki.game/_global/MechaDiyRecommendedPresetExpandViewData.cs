using System;
using CSharpScript.Game.Ui;

public class MechaDiyRecommendedPresetExpandViewData : UiViewData
{
	public MechaDiyRecommendedPresetData PresetData { get; }

	public Action<int, int> SelectCallback { get; }

	public MechaDiyRecommendedPresetExpandViewData(MechaDiyRecommendedPresetData presetData, Action<int, int> selectCallback)
	{
		PresetData = presetData;
		SelectCallback = selectCallback;
	}
}
