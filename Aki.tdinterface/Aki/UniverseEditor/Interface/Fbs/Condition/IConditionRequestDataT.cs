namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IConditionRequestDataT
{
	public int RequestId { get; set; }

	public string Uid { get; set; }

	public TConditionDebugDataUnion ConditionGroup { get; set; }

	public IConditionRequestDataT()
	{
		RequestId = 0;
		Uid = null;
		ConditionGroup = null;
	}
}
