namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IListenEntitySelfEventConditionT
{
	public ECondition Type { get; set; }

	public string EventKey { get; set; }

	public bool ResetAfterConditionMet { get; set; }

	public byte NullMask { get; set; }

	public IListenEntitySelfEventConditionT()
	{
		Type = ECondition.CompareVar;
		EventKey = null;
		ResetAfterConditionMet = false;
		NullMask = 0;
	}
}
