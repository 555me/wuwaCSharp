namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IEaseCurvePresetT
{
	public EEaseCurveType Type { get; set; }

	public EPresetEaseType PresetType { get; set; }

	public IEaseCurvePresetT()
	{
		Type = EEaseCurveType.Preset;
		PresetType = EPresetEaseType.Linear;
	}
}
