using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IInterludeActionsT
{
	public List<IActionInfoT> InterludeActionList { get; set; }

	public List<int> DestroyEntityIds { get; set; }

	public bool IsFadeIn { get; set; }

	public bool IsFadeOut { get; set; }

	public byte NullMask { get; set; }

	public IInterludeActionsT()
	{
		InterludeActionList = null;
		DestroyEntityIds = null;
		IsFadeIn = false;
		IsFadeOut = false;
		NullMask = 0;
	}
}
