using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IDisableExploreSkillT
{
	public bool PlaceTemporaryTeleport { get; set; }

	public bool IsComplementary { get; set; }

	public List<EExploreSkillType> ExploreSkillList { get; set; }

	public byte NullMask { get; set; }

	public IDisableExploreSkillT()
	{
		PlaceTemporaryTeleport = false;
		IsComplementary = false;
		ExploreSkillList = null;
		NullMask = 0;
	}
}
