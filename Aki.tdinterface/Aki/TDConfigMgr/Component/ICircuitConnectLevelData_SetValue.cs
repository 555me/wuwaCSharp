using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class ICircuitConnectLevelData_SetValue
{
	public ICircuitConnectModeBase Mode;

	public float RotationSpeed;

	public float ConnectTolerance;

	public List<ICircuitConnectLinkageGroup> LinkageGroups;

	public List<ICircuitConnectLayout> Layout;
}
