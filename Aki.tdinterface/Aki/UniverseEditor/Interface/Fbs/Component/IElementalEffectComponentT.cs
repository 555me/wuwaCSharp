using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IElementalEffectComponentT
{
	public bool Disabled { get; set; }

	public TElementalMatchConfigUnion MatchConfig { get; set; }

	public TElementalRangeUnion Range { get; set; }

	public List<IElementalMatchActionsT> OnActiveEffectActions { get; set; }

	public List<IElementalMatchActionsT> OnLoseEffectActions { get; set; }

	public byte NullMask { get; set; }

	public IElementalEffectComponentT()
	{
		Disabled = false;
		MatchConfig = null;
		Range = null;
		OnActiveEffectActions = null;
		OnLoseEffectActions = null;
		NullMask = 0;
	}
}
