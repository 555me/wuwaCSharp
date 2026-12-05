using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class ILiveInteractScOption_SetValue
{
	public ESystemOptionType Type;

	public List<ISystemOption> SystemOptions;

	public bool? KeepPreTalkItem;

	public List<int> ScIds;
}
