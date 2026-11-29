using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IBvbUseItemCardSkillT
{
	public EBvbPlayerOperationType Type { get; set; }

	public List<int> BoardPosIndexList { get; set; }

	public byte NullMask { get; set; }

	public IBvbUseItemCardSkillT()
	{
		Type = EBvbPlayerOperationType.BvbDeploy;
		BoardPosIndexList = null;
		NullMask = 0;
	}
}
