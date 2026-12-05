namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckIsInRideFlyingCarGameplayT
{
	public ECondition Type { get; set; }

	public bool IsIn { get; set; }

	public ICheckIsInRideFlyingCarGameplayT()
	{
		Type = ECondition.CompareVar;
		IsIn = false;
	}
}
