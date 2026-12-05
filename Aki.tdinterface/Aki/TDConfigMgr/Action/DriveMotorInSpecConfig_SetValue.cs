using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class DriveMotorInSpecConfig_SetValue
{
	public IMotorParamsChangeConfig MotorParamsChangeConfig;

	public bool? IsEnableNitrogen;

	public List<EPlayerInputConstraintType>? DisableInput;

	public float Duration;

	public bool? IsAffectedByTimeStop;

	public bool? CanBeInterrupted;
}
