namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IChangeFightTeamT
{
	public int TeamIndex { get; set; }

	public byte NullMask { get; set; }

	public IChangeFightTeamT()
	{
		TeamIndex = 0;
		NullMask = 0;
	}
}
