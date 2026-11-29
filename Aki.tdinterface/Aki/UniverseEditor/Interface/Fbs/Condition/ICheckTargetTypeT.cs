namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckTargetTypeT
{
	public ECheckTargetType Type { get; set; }

	public ICheckTargetTypeT()
	{
		Type = ECheckTargetType.AllPlayer;
	}
}
