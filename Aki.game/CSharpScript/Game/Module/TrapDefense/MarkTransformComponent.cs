namespace CSharpScript.Game.Module.TrapDefense;

public class MarkTransformComponent : TrapMapComponentBase
{
	public override ETrapDefenseMapComponent ComponentType => ETrapDefenseMapComponent.MarkTransformComponent;

	public MarkTransformComponent(TrapMapEntity parent)
		: base(parent)
	{
	}
}
