namespace Aki.UniverseEditor.Interface.Fbs.Occupation;

public class IAwakeEntityRefSourceT
{
	public ERefSourceType Type { get; set; }

	public int EntityId { get; set; }

	public IAwakeEntityRefSourceT()
	{
		Type = ERefSourceType.AwakeEntity;
		EntityId = 0;
	}
}
