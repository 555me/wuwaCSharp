namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IEffectAreaModeT
{
	public EEffectAreaType Type { get; set; }

	public IEffectAreaModeT()
	{
		Type = EEffectAreaType.BuffArea;
	}
}
