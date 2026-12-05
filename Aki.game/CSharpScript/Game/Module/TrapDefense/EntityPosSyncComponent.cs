namespace CSharpScript.Game.Module.TrapDefense;

public class EntityPosSyncComponent : TrapMapComponentBase
{
	public override ETrapDefenseMapComponent ComponentType => ETrapDefenseMapComponent.EntityPosSyncComponent;

	public EntityPosSyncComponent(TrapMapEntity parent)
		: base(parent)
	{
	}
}
