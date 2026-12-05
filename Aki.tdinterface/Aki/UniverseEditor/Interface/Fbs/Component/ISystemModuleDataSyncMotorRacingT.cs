using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Common;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISystemModuleDataSyncMotorRacingT
{
	public ESyncDataSystemType Type { get; set; }

	public int MotorParkourId { get; set; }

	public List<IMotorParkourSystemVarT> Vars { get; set; }

	public ISystemModuleDataSyncMotorRacingT()
	{
		Type = ESyncDataSystemType.MotorRacing;
		MotorParkourId = 0;
		Vars = null;
	}
}
