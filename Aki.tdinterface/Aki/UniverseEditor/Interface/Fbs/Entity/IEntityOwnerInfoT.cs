namespace Aki.UniverseEditor.Interface.Fbs.Entity;

public class IEntityOwnerInfoT
{
	public EEntityOwnerType Type { get; set; }

	public IEntityOwnerInfoT()
	{
		Type = EEntityOwnerType.Quest;
	}
}
