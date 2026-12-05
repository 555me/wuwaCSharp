namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IOnlinePlayerConditionTargetHostT
{
	public EOnlinePlayerConditionTarget Type { get; set; }

	public IOnlinePlayerConditionTargetHostT()
	{
		Type = EOnlinePlayerConditionTarget.Host;
	}
}
