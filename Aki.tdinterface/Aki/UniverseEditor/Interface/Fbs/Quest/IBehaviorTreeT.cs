using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IBehaviorTreeT
{
	public List<IVarDefineT> Vars { get; set; }

	public IStartBtNodeT Root { get; set; }

	public List<int> _SelectedNodeIds { get; set; }

	public List<IFavoriteBtNodeInfoT> _FavoriteNodes { get; set; }

	public byte NullMask { get; set; }

	public IBehaviorTreeT()
	{
		Vars = null;
		Root = null;
		_SelectedNodeIds = null;
		_FavoriteNodes = null;
		NullMask = 0;
	}
}
