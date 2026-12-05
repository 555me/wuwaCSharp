using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ILogicNodeOccupationT
{
	public List<string> Occupations { get; set; }

	public string TidDesc { get; set; }

	public List<IActionInfoT> ExitActions { get; set; }

	public List<IActionInfoT> ReenterActions { get; set; }

	public List<int> BanInteractEntities { get; set; }

	public bool ReclaimOccupationWhenEnter { get; set; }

	public byte NullMask { get; set; }

	public ILogicNodeOccupationT()
	{
		Occupations = null;
		TidDesc = null;
		ExitActions = null;
		ReenterActions = null;
		BanInteractEntities = null;
		ReclaimOccupationWhenEnter = false;
		NullMask = 0;
	}
}
