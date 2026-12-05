using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IBubbleComponentT
{
	public bool Disabled { get; set; }

	public List<int> NpcIds { get; set; }

	public float EnterRange { get; set; }

	public float LeaveRange { get; set; }

	public bool IsRangeFollowEntity { get; set; }

	public List<IConditionBubbleDataT> Flows { get; set; }

	public int TimberId { get; set; }

	public float Scale { get; set; }

	public bool IsAudioOccludedByScene { get; set; }

	public IBubbleRangeCylinderConfigT TriggerCylinderConfig { get; set; }

	public bool IsPlayMouthAnim { get; set; }

	public byte NullMask { get; set; }

	public IBubbleComponentT()
	{
		Disabled = false;
		NpcIds = null;
		EnterRange = 0f;
		LeaveRange = 0f;
		IsRangeFollowEntity = false;
		Flows = null;
		TimberId = 0;
		Scale = 0f;
		IsAudioOccludedByScene = false;
		TriggerCylinderConfig = null;
		IsPlayMouthAnim = false;
		NullMask = 0;
	}
}
