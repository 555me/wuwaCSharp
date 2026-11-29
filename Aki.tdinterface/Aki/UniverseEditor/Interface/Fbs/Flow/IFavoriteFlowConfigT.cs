using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Flow;

public class IFavoriteFlowConfigT
{
	public bool _FoldedForTree { get; set; }

	public List<IFavoriteFlowNodeInfoT> FavoriteFlowNodes { get; set; }

	public byte NullMask { get; set; }

	public IFavoriteFlowConfigT()
	{
		_FoldedForTree = false;
		FavoriteFlowNodes = null;
		NullMask = 0;
	}
}
