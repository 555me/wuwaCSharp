namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetupMoraleSystemT
{
	public int MoralePlayId { get; set; }

	public bool IsOn { get; set; }

	public ISetupMoraleSystemT()
	{
		MoralePlayId = 0;
		IsOn = false;
	}
}
