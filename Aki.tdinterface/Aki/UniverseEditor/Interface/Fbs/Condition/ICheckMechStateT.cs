namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckMechStateT
{
	public ECondition Type { get; set; }

	public ICheckPlayerInMechT Condition { get; set; }

	public ICheckMechStateT()
	{
		Type = ECondition.CompareVar;
		Condition = null;
	}
}
