namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IChargeSlashScanEffectT
{
	public ESpecificScanType Type { get; set; }

	public int TriggerPosEntityId { get; set; }

	public IChargeSlashScanEffectT()
	{
		Type = ESpecificScanType.None;
		TriggerPosEntityId = 0;
	}
}
