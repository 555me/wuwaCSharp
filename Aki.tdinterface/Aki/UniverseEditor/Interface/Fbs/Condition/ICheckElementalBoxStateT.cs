namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckElementalBoxStateT
{
	public ECondition Type { get; set; }

	public TElementalBoxStateTargetUnion Target { get; set; }

	public ICheckElementalBoxStateT()
	{
		Type = ECondition.CompareVar;
		Target = null;
	}
}
