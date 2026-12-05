namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IEaseCurveTypeT
{
	public EEaseCurveType Type { get; set; }

	public IEaseCurveTypeT()
	{
		Type = EEaseCurveType.Preset;
	}
}
