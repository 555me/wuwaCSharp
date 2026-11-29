namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IEaseCurveCustomT
{
	public EEaseCurveType Type { get; set; }

	public string CustomCurve { get; set; }

	public IEaseCurveCustomT()
	{
		Type = EEaseCurveType.Preset;
		CustomCurve = null;
	}
}
