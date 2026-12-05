namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IToggleScanSplineEffectT
{
	public ETraceSplineOptionType Type { get; set; }

	public IToggleScanSplineEffectT()
	{
		Type = ETraceSplineOptionType.Open;
	}
}
