namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IActorVisibilityEffectTypeT
{
	public EActorVisibilityEffectType Type { get; set; }

	public IActorVisibilityEffectTypeT()
	{
		Type = EActorVisibilityEffectType.Default;
	}
}
