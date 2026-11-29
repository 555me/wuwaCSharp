namespace CSharpScript.Game.Module.MechanismTimeline;

public class MechanismEventEntityContext(int entityId, long createDataId, int pbDataId) : MechanismEventContext
{
	public readonly int EntityId = entityId;

	public readonly long CreateDataId = createDataId;

	public readonly int PbDataId = pbDataId;

	public override EMechanismEventContextType ContextType => EMechanismEventContextType.Entity;
}
