using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.PerformerAI;

public class IPerformerAiBtTreeT
{
	public IPerformerAiStartT Root { get; set; }

	public List<int> _StSelectedNodeIds { get; set; }

	public byte NullMask { get; set; }

	public IPerformerAiBtTreeT()
	{
		Root = null;
		_StSelectedNodeIds = null;
		NullMask = 0;
	}
}
