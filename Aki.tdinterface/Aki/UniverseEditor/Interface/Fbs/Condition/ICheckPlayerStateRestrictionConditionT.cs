namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckPlayerStateRestrictionConditionT
{
	public ECondition Type { get; set; }

	public int RestrictionId { get; set; }

	public TOnlinePlayerConditionTargetUnion OnlinePlayerConditionTargetOption { get; set; }

	public ICheckPlayerStateRestrictionConditionT()
	{
		Type = ECondition.CompareVar;
		RestrictionId = 0;
		OnlinePlayerConditionTargetOption = null;
	}
}
