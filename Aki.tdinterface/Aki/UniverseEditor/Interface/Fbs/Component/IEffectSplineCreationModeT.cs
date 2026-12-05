namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IEffectSplineCreationModeT
{
	public EEffectSplineCreateMode Type { get; set; }

	public IEffectSplineCreationModeT()
	{
		Type = EEffectSplineCreateMode.WholeLine;
	}
}
