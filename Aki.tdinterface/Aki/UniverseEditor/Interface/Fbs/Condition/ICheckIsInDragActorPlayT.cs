namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckIsInDragActorPlayT
{
	public ECondition Type { get; set; }

	public bool IsIn { get; set; }

	public ICheckIsInDragActorPlayT()
	{
		Type = ECondition.CompareVar;
		IsIn = false;
	}
}
