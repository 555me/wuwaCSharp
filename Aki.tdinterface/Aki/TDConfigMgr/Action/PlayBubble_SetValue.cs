namespace Aki.TDConfigMgr.Action;

public class PlayBubble_SetValue
{
	public int? EntityId;

	public IBubbleIndex Flow;

	public bool? IsRangeFollowEntity;

	public bool? IsAudioOccludedByScene;

	public IBubbleRangeCylinderConfig? TriggerCylinderConfig;

	public bool? IsPlayMouthAnim;
}
