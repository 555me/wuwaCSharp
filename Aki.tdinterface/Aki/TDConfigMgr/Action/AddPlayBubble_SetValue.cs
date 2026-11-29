using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class AddPlayBubble_SetValue
{
	public List<int> EntityIds;

	public float? EnterRadius;

	public float? LeaveRadius;

	public bool? IsRangeFollowEntity;

	public IBubbleIndex Flow;

	public int? WaitTime;

	public bool? RedDot;

	public bool? IsAudioOccludedByScene;

	public IBubbleRangeCylinderConfig? TriggerCylinderConfig;

	public bool? IsPlayMouthAnim;
}
