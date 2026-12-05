namespace Aki.UniverseEditor.Interface.Fbs.Entity;

public class IEntityOwnerLevelPlayT
{
	public EEntityOwnerType Type { get; set; }

	public int LevelPlayId { get; set; }

	public IEntityOwnerLevelPlayT()
	{
		Type = EEntityOwnerType.Quest;
		LevelPlayId = 0;
	}
}
