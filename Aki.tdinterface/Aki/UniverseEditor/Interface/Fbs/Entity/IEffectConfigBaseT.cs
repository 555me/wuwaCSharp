namespace Aki.UniverseEditor.Interface.Fbs.Entity;

public class IEffectConfigBaseT
{
	public EEffectConfigType Type { get; set; }

	public IEffectConfigBaseT()
	{
		Type = EEffectConfigType.Death;
	}
}
