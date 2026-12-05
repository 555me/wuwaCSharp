namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IListenEntityThroughPortalT
{
	public ECondition Type { get; set; }

	public TTargetEntityUnion CheckTarget { get; set; }

	public int PortalEntityId { get; set; }

	public IListenEntityThroughPortalT()
	{
		Type = ECondition.CompareVar;
		CheckTarget = null;
		PortalEntityId = 0;
	}
}
