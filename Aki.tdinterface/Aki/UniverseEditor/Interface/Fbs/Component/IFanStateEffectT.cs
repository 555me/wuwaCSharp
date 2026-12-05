namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IFanStateEffectT
{
	public string EntityState { get; set; }

	public IFanEffectConfigT EffectConfig { get; set; }

	public IFanStateEffectT()
	{
		EntityState = null;
		EffectConfig = null;
	}
}
