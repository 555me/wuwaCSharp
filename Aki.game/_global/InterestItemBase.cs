public class InterestItemBase
{
	[StaticVariableRuleIgnore]
	protected static Vector TempVector1 = Vector.Create();

	public virtual EInterestItemType Type => EInterestItemType.Position;

	public virtual bool GetLocation(Vector outVector)
	{
		return false;
	}

	public virtual string GetDebugInfo()
	{
		return "";
	}
}
