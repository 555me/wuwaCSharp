using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IBvbRecycleBoardCardT
{
	public EBvbPlayerOperationType Type { get; set; }

	public int BoardPosIndex { get; set; }

	public List<int> BoardPosIndexList { get; set; }

	public byte NullMask { get; set; }

	public IBvbRecycleBoardCardT()
	{
		Type = EBvbPlayerOperationType.BvbDeploy;
		BoardPosIndex = 0;
		BoardPosIndexList = null;
		NullMask = 0;
	}
}
