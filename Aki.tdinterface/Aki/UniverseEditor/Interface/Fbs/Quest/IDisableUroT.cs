using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IDisableUroT
{
	public ELogicProgramSpecialProcess Type { get; set; }

	public List<int> EntityIds { get; set; }

	public IDisableUroT()
	{
		Type = ELogicProgramSpecialProcess.DisableURO;
		EntityIds = null;
	}
}
