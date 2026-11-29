using CSharpScript.Game.NewWorld.Pawn.Component;

namespace CSharpScript.Game.NewWorld.Pawn.Controllers;

public class SubEntityInteractLogicController
{
	public Entity? MasterEntity;

	public Entity? Entity;

	protected CreatureDataComponent? CreatureDataComp;

	protected PawnInteractController? InteractComp;

	[StaticVariableRuleIgnore]
	protected static Vector TmpVector = Vector.Create();

	[StaticVariableRuleIgnore]
	protected static Vector TmpVector2 = Vector.Create();

	public SubEntityInteractLogicController(CreatureDataComponent creatureDataComp)
	{
		CreatureDataComp = creatureDataComp;
		Entity = ((EntityComponent)creatureDataComp).Entity;
		InteractComp = Entity.GetComponent<PawnInteractNewComponent>()?.GetInteractController();
	}

	public virtual bool Possess(Entity masterEntity, bool force = false)
	{
		return true;
	}

	public virtual bool UnPossess(Entity masterEntity)
	{
		return true;
	}

	public bool IsPossessed()
	{
		return MasterEntity != null;
	}

	public bool IsPossessedBy(Entity masterEntity)
	{
		if (MasterEntity != null)
		{
			return MasterEntity == masterEntity;
		}
		return false;
	}

	public virtual void Dispose()
	{
		MasterEntity = null;
		Entity = null;
		CreatureDataComp = null;
		InteractComp = null;
	}
}
