namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IEffectSplineWholeLineModeT
{
	public EEffectSplineCreateMode Type { get; set; }

	public IEffectSplineWholeLineModeT()
	{
		Type = EEffectSplineCreateMode.WholeLine;
	}
}
