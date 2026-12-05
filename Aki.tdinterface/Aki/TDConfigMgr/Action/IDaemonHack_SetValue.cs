using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class IDaemonHack_SetValue
{
	public ESimpleGameplayType Type;

	public List<int> Ids;

	public bool? FinishOnClose;
}
