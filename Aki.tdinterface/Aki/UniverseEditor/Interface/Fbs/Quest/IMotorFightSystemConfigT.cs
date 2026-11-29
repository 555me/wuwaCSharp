using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IMotorFightSystemConfigT
{
	public EEnableSystemType Type { get; set; }

	public List<IMotorFightSystemVarT> Vars { get; set; }

	public IMotorFightSystemConfigT()
	{
		Type = EEnableSystemType.GradingSystem;
		Vars = null;
	}
}
