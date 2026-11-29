using System.Collections.Generic;

namespace Aki.TDConfigMgr.Quest;

public class IPhotographCondition_SetValue
{
	public string TidTip;

	public IPhotographTarget Target;

	public List<IPhotographSubTarget>? SubTargets;

	public string? EdTidTip;
}
