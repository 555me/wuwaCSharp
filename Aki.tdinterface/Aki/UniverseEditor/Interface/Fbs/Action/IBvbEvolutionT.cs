using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IBvbEvolutionT
{
	public EBvbPlayerOperationType Type { get; set; }

	public int HandCardIndex { get; set; }

	public int BoardPosIndex { get; set; }

	public List<int> BoardPosIndexList { get; set; }

	public byte NullMask { get; set; }

	public IBvbEvolutionT()
	{
		Type = EBvbPlayerOperationType.BvbDeploy;
		HandCardIndex = 0;
		BoardPosIndex = 0;
		BoardPosIndexList = null;
		NullMask = 0;
	}
}
