namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISheriffChangeCriminalIdentityT
{
	public int CriminalId { get; set; }

	public int IdentityId { get; set; }

	public ISheriffChangeCriminalIdentityT()
	{
		CriminalId = 0;
		IdentityId = 0;
	}
}
