using System.Collections.Generic;
using Aki.TDConfigMgr.Action;

namespace Aki.TDConfigMgr.Component;

public class BubbleComponent_SetValue
{
	public bool? Disabled;

	public bool? EdIsLocked;

	public List<int> NpcIds;

	public float EnterRange;

	public float LeaveRange;

	public bool? IsRangeFollowEntity;

	public List<IConditionBubbleData> Flows;

	public int? TimberId;

	public float? Scale;

	public bool? IsAudioOccludedByScene;

	public IBubbleRangeCylinderConfig? TriggerCylinderConfig;

	public bool? IsPlayMouthAnim;
}
