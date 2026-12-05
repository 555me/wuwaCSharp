using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IMotorConstraintConfigT
{
	public List<EPlayerInputConstraintType> DisableInput { get; set; }

	public byte NullMask { get; set; }

	public IMotorConstraintConfigT()
	{
		DisableInput = null;
		NullMask = 0;
	}
}
