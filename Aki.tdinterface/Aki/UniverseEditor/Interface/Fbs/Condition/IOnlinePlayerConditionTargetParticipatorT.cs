namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IOnlinePlayerConditionTargetParticipatorT
{
	public EOnlinePlayerConditionTarget Type { get; set; }

	public bool AnyPlayer { get; set; }

	public IOnlinePlayerConditionTargetParticipatorT()
	{
		Type = EOnlinePlayerConditionTarget.Host;
		AnyPlayer = false;
	}
}
