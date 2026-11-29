using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IQuickHackSkillContentT
{
	public string EntityState { get; set; }

	public List<IActionInfoT> Actions { get; set; }

	public IQuickHackSkillContentT()
	{
		EntityState = null;
		Actions = null;
	}
}
