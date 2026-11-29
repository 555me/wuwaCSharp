using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class IExtraAiAlert_SetValue
{
	public int? MoveAlert;

	public int? StopAlert;

	public List<IStateAlert>? SelfStateAlert;
}
