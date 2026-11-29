namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IPhotographSubTargetT
{
	public EPhotographSubTargetType Type { get; set; }

	public IPhotographSubTargetT()
	{
		Type = EPhotographSubTargetType.SpecificRole;
	}
}
