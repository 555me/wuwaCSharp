namespace Aki.UniverseEditor.Interface.Fbs.Entity;

public class IEntityOwnerEntityT
{
	public EEntityOwnerType Type { get; set; }

	public int LevelId { get; set; }

	public int EntityId { get; set; }

	public string FromFlowUid { get; set; }

	public IEntityOwnerEntityT()
	{
		Type = EEntityOwnerType.Quest;
		LevelId = 0;
		EntityId = 0;
		FromFlowUid = null;
	}
}
