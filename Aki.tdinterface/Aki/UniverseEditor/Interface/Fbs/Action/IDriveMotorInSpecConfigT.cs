using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IDriveMotorInSpecConfigT
{
	public TMotorParamsChangeConfigUnion MotorParamsChangeConfig { get; set; }

	public bool IsEnableNitrogen { get; set; }

	public List<EPlayerInputConstraintType> DisableInput { get; set; }

	public float Duration { get; set; }

	public bool IsAffectedByTimeStop { get; set; }

	public bool CanBeInterrupted { get; set; }

	public byte NullMask { get; set; }

	public IDriveMotorInSpecConfigT()
	{
		MotorParamsChangeConfig = null;
		IsEnableNitrogen = false;
		DisableInput = null;
		Duration = 0f;
		IsAffectedByTimeStop = false;
		CanBeInterrupted = false;
		NullMask = 0;
	}
}
