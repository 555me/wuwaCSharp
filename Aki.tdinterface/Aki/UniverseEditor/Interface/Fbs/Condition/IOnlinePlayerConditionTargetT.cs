namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IOnlinePlayerConditionTargetT
{
	public EOnlinePlayerConditionTarget Type { get; set; }

	public IOnlinePlayerConditionTargetT()
	{
		Type = EOnlinePlayerConditionTarget.Host;
	}
}
