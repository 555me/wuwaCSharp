namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IPlayerAttributeTypeT
{
	public EPlayerAttributeType Type { get; set; }

	public IPlayerAttributeTypeT()
	{
		Type = EPlayerAttributeType.Health;
	}
}
