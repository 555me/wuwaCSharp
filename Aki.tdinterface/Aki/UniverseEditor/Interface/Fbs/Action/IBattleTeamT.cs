namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IBattleTeamT
{
	public ETeamType Type { get; set; }

	public IBattleTeamT()
	{
		Type = ETeamType.Current;
	}
}
