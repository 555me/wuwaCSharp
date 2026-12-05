namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISheriffChangeCriminalStateT
{
	public int CriminalId { get; set; }

	public ESheriffCriminalState CriminalState { get; set; }

	public ISheriffChangeCriminalStateT()
	{
		CriminalId = 0;
		CriminalState = ESheriffCriminalState.None;
	}
}
