namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IEffectSplineEquidistantPointModeT
{
	public EEffectSplineCreateMode Type { get; set; }

	public int Space { get; set; }

	public IEffectSplineEquidistantPointModeT()
	{
		Type = EEffectSplineCreateMode.WholeLine;
		Space = 0;
	}
}
