namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICurrentTeamT
{
	public ETeamType Type { get; set; }

	public ICurrentTeamT()
	{
		Type = ETeamType.Current;
	}
}
