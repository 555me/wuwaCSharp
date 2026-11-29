namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IFlyingFeatherScanEffectT
{
	public ESpecificScanType Type { get; set; }

	public int TriggerPosEntityId { get; set; }

	public IFlyingFeatherScanEffectT()
	{
		Type = ESpecificScanType.None;
		TriggerPosEntityId = 0;
	}
}
