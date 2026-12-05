namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IAllPlayerTypeT
{
	public ECheckTargetType Type { get; set; }

	public IAllPlayerTypeT()
	{
		Type = ECheckTargetType.AllPlayer;
	}
}
