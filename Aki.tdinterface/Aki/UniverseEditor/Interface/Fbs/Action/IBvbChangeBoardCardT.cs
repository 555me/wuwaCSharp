using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IBvbChangeBoardCardT
{
	public EBvbPlayerOperationType Type { get; set; }

	public int BoardPosIndex { get; set; }

	public List<int> BoardPosIndexList { get; set; }

	public byte NullMask { get; set; }

	public IBvbChangeBoardCardT()
	{
		Type = EBvbPlayerOperationType.BvbDeploy;
		BoardPosIndex = 0;
		BoardPosIndexList = null;
		NullMask = 0;
	}
}
