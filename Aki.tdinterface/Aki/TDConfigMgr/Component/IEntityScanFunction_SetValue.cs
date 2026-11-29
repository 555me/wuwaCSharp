using Aki.TDConfigMgr.Action;

namespace Aki.TDConfigMgr.Component;

public class IEntityScanFunction_SetValue
{
	public int ScanId;

	public bool IsConcealed;

	public IScanTraceEffect? TraceEffect;

	public ESpecificScanType? SpecificScanType;
}
