namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ITargetAttributeT
{
	public ETargetType Type { get; set; }

	public ITargetAttributeT()
	{
		Type = ETargetType.Player;
	}
}
