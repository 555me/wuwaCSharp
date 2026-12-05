namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IActorVisibilityEffectDefaultT
{
	public EActorVisibilityEffectType Type { get; set; }

	public IActorVisibilityEffectDefaultT()
	{
		Type = EActorVisibilityEffectType.Default;
	}
}
