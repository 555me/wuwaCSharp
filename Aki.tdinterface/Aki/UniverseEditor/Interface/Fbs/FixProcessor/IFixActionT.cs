using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.FixProcessor;

public class IFixActionT
{
	public string Timing { get; set; }

	public IConditionGroupT Condition { get; set; }

	public List<IActionInfoT> ThenActions { get; set; }

	public bool Period { get; set; }

	public float CheckPeriod { get; set; }

	public byte NullMask { get; set; }

	public IFixActionT()
	{
		Timing = null;
		Condition = null;
		ThenActions = null;
		Period = false;
		CheckPeriod = 0f;
		NullMask = 0;
	}
}
