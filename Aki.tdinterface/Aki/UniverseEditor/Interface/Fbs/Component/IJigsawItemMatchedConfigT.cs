using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IJigsawItemMatchedConfigT
{
	public IPieceIndexT TargetIndex { get; set; }

	public List<int> JigsawItemIds { get; set; }

	public List<IActionInfoT> Actions { get; set; }

	public List<IConditionActionT> ConditionActions { get; set; }

	public List<IActionInfoT> UnmatchedActions { get; set; }

	public byte NullMask { get; set; }

	public IJigsawItemMatchedConfigT()
	{
		TargetIndex = null;
		JigsawItemIds = null;
		Actions = null;
		ConditionActions = null;
		UnmatchedActions = null;
		NullMask = 0;
	}
}
