using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IGradingSystemConfigT
{
	public EEnableSystemType Type { get; set; }

	public int GradingSystemId { get; set; }

	public List<IGradingSystemVarT> Vars { get; set; }

	public byte NullMask { get; set; }

	public IGradingSystemConfigT()
	{
		Type = EEnableSystemType.GradingSystem;
		GradingSystemId = 0;
		Vars = null;
		NullMask = 0;
	}
}
