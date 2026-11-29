using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Common;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IMotorRacingSystemConfigT
{
	public EEnableSystemType Type { get; set; }

	public int MotorParkourId { get; set; }

	public List<IMotorParkourSystemVarT> SystemVars { get; set; }

	public IMotorRacingSystemConfigT()
	{
		Type = EEnableSystemType.GradingSystem;
		MotorParkourId = 0;
		SystemVars = null;
	}
}
