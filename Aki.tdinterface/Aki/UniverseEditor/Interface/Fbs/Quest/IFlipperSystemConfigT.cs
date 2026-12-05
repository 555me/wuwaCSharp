using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IFlipperSystemConfigT
{
	public EEnableSystemType Type { get; set; }

	public List<IFlipperSystemVarT> Vars { get; set; }

	public IFlipperSystemConfigT()
	{
		Type = EEnableSystemType.GradingSystem;
		Vars = null;
	}
}
