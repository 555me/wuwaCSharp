using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class IStateRotationConfig_SetValue
{
	public string State;

	public bool IsLoop;

	public IStartRotationConfig? StartRotationConfig;

	public string? RotatePoint;

	public List<IRotationConfig>? RotationConfig;

	public List<IKeyRotatorConfig>? KeyRotatorConfig;

	public List<IAxisAngleMethodConfig>? AxisAngleMethodConfig;

	public bool? KeepLastRotation;
}
