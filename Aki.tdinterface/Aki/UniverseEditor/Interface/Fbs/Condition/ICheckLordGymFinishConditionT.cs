namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckLordGymFinishConditionT
{
	public ECondition Type { get; set; }

	public int LordGymId { get; set; }

	public ICheckLordGymFinishConditionT()
	{
		Type = ECondition.CompareVar;
		LordGymId = 0;
	}
}
