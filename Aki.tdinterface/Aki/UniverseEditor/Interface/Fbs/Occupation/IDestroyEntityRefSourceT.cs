namespace Aki.UniverseEditor.Interface.Fbs.Occupation;

public class IDestroyEntityRefSourceT
{
	public ERefSourceType Type { get; set; }

	public int EntityId { get; set; }

	public IDestroyEntityRefSourceT()
	{
		Type = ERefSourceType.AwakeEntity;
		EntityId = 0;
	}
}
