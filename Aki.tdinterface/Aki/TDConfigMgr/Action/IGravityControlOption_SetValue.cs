using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class IGravityControlOption_SetValue
{
	public ESystemOptionType Type;

	public List<ISystemOption> SystemOptions;

	public bool? KeepPreTalkItem;
}
