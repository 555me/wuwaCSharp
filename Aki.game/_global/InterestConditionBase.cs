public class InterestConditionBase
{
	[StaticVariableRuleIgnore]
	protected static Vector TmpVector1 = Vector.Create();

	public virtual EInterestConditionType Type => EInterestConditionType.Angle;

	public virtual bool CheckCondition(Entity entity, InterestItemBase item)
	{
		return false;
	}
}
