namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckOnlinePlayerT
{
	public ECheckEntity Type { get; set; }

	public TOnlinePlayerConditionTargetUnion OnlinePlayerConditionTargetOption { get; set; }

	public ICheckOnlinePlayerT()
	{
		Type = ECheckEntity.OnlinePlayer;
		OnlinePlayerConditionTargetOption = null;
	}
}
