namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IPhotographTargetT
{
	public EPhotographTargetType Type { get; set; }

	public IPhotographTargetT()
	{
		Type = EPhotographTargetType.Player;
	}
}
