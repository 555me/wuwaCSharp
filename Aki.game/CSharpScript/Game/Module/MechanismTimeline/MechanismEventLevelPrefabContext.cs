namespace CSharpScript.Game.Module.MechanismTimeline;

public class MechanismEventLevelPrefabContext(int pbDataId, int levelPrefabHandleId) : MechanismEventContext
{
	public readonly int PbDataId = pbDataId;

	public readonly int LevelPrefabHandleId = levelPrefabHandleId;

	public override EMechanismEventContextType ContextType => EMechanismEventContextType.LevelPrefab;
}
