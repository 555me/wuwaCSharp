namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPlayBubbleT
{
	public int EntityId { get; set; }

	public IBubbleIndexT Flow { get; set; }

	public bool IsRangeFollowEntity { get; set; }

	public bool IsAudioOccludedByScene { get; set; }

	public IBubbleRangeCylinderConfigT TriggerCylinderConfig { get; set; }

	public bool IsPlayMouthAnim { get; set; }

	public byte NullMask { get; set; }

	public IPlayBubbleT()
	{
		EntityId = 0;
		Flow = null;
		IsRangeFollowEntity = false;
		IsAudioOccludedByScene = false;
		TriggerCylinderConfig = null;
		IsPlayMouthAnim = false;
		NullMask = 0;
	}
}
