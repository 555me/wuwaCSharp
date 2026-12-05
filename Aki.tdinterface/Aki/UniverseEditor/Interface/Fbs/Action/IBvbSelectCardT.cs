using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IBvbSelectCardT
{
	public EBvbPlayerOperationType Type { get; set; }

	public List<int> CardIdList { get; set; }

	public byte NullMask { get; set; }

	public IBvbSelectCardT()
	{
		Type = EBvbPlayerOperationType.BvbDeploy;
		CardIdList = null;
		NullMask = 0;
	}
}
