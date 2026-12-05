namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckPlayerIsInMotorcycleCruiseT
{
	public ECondition Type { get; set; }

	public bool IsInMotorcycleCruise { get; set; }

	public ICheckPlayerIsInMotorcycleCruiseT()
	{
		Type = ECondition.CompareVar;
		IsInMotorcycleCruise = false;
	}
}
