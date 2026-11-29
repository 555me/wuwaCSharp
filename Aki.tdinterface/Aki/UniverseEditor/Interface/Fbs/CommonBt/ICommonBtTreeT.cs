using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.CommonBt;

public class ICommonBtTreeT
{
	public ICommonBtStartT Root { get; set; }

	public List<int> _SelectedNodeIds { get; set; }

	public byte NullMask { get; set; }

	public ICommonBtTreeT()
	{
		Root = null;
		_SelectedNodeIds = null;
		NullMask = 0;
	}
}
