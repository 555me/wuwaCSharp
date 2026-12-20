using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class ICircuitConnect_SetValue
{
	public ETurntableConnectorGameplayType Type;

	public ICircuitConnectModeBase Mode;

	public ICircuitConnectPowerOutputDirectionBase? PowerOutputDirection;

	public float RotationSpeed;

	public float ConnectTolerance;

	public float? AngleTolerance;

	public List<ICircuitConnectLinkageGroup> LinkageGroups;
}
