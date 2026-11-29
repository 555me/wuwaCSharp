namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckIsInDollGrabGamePlayT
{
	public ECondition Type { get; set; }

	public bool IsIn { get; set; }

	public int DollGrabEntityId { get; set; }

	public ICheckIsInDollGrabGamePlayT()
	{
		Type = ECondition.CompareVar;
		IsIn = false;
		DollGrabEntityId = 0;
	}
}
