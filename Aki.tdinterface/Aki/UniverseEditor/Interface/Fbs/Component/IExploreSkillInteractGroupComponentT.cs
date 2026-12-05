using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IExploreSkillInteractGroupComponentT
{
	public bool Disabled { get; set; }

	public List<IExploreSkillInteractT> ExploreSkillInteractList { get; set; }

	public byte NullMask { get; set; }

	public IExploreSkillInteractGroupComponentT()
	{
		Disabled = false;
		ExploreSkillInteractList = null;
		NullMask = 0;
	}
}
