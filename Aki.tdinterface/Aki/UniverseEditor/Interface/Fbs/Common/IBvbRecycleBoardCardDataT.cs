namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IBvbRecycleBoardCardDataT
{
	public EGoalActType Type { get; set; }

	public IBvbRecycleBoardCardDataT()
	{
		Type = EGoalActType.Deploy;
	}
}
