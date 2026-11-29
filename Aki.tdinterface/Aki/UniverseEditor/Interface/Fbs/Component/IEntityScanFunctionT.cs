using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IEntityScanFunctionT
{
	public int ScanId { get; set; }

	public bool IsConcealed { get; set; }

	public IScanTraceEffectT TraceEffect { get; set; }

	public ESpecificScanType SpecificScanType { get; set; }

	public byte NullMask { get; set; }

	public IEntityScanFunctionT()
	{
		ScanId = 0;
		IsConcealed = false;
		TraceEffect = null;
		SpecificScanType = ESpecificScanType.None;
		NullMask = 0;
	}
}
