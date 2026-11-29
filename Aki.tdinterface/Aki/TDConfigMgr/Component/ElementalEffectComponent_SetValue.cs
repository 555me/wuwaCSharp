using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class ElementalEffectComponent_SetValue
{
	public bool? Disabled;

	public bool? EdIsLocked;

	public IElementalMatchBase MatchConfig;

	public IElementalRangeTypeBase Range;

	public List<IElementalMatchActions>? OnActiveEffectActions;

	public List<IElementalMatchActions>? OnLoseEffectActions;
}
