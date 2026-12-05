namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckIsInDartGameplayT
{
	public ECondition Type { get; set; }

	public bool IsIn { get; set; }

	public ICheckIsInDartGameplayT()
	{
		Type = ECondition.CompareVar;
		IsIn = false;
	}
}
