using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ILogicProgramSpecialProcessT
{
	public List<IDisableUroT> SpecialProcessList { get; set; }

	public ILogicProgramSpecialProcessT()
	{
		SpecialProcessList = null;
	}
}
