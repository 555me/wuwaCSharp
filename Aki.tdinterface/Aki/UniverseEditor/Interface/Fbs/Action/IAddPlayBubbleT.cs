using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IAddPlayBubbleT
{
	public List<int> EntityIds { get; set; }

	public float EnterRadius { get; set; }

	public float LeaveRadius { get; set; }

	public bool IsRangeFollowEntity { get; set; }

	public IBubbleIndexT Flow { get; set; }

	public int WaitTime { get; set; }

	public bool RedDot { get; set; }

	public bool IsAudioOccludedByScene { get; set; }

	public IBubbleRangeCylinderConfigT TriggerCylinderConfig { get; set; }

	public bool IsPlayMouthAnim { get; set; }

	public byte NullMask { get; set; }

	public IAddPlayBubbleT()
	{
		EntityIds = null;
		EnterRadius = 0f;
		LeaveRadius = 0f;
		IsRangeFollowEntity = false;
		Flow = null;
		WaitTime = 0;
		RedDot = false;
		IsAudioOccludedByScene = false;
		TriggerCylinderConfig = null;
		IsPlayMouthAnim = false;
		NullMask = 0;
	}
}
