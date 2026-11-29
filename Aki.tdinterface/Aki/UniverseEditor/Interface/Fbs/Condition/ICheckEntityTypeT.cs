namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckEntityTypeT
{
	public ECheckEntity Type { get; set; }

	public ICheckEntityTypeT()
	{
		Type = ECheckEntity.OnlinePlayer;
	}
}
