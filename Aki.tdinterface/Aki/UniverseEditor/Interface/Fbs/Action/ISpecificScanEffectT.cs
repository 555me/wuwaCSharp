namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISpecificScanEffectT
{
	public ESpecificScanType Type { get; set; }

	public ISpecificScanEffectT()
	{
		Type = ESpecificScanType.None;
	}
}
