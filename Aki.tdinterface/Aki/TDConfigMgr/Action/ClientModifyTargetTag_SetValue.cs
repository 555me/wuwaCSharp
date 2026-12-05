using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class ClientModifyTargetTag_SetValue
{
	public bool IsAddTag;

	public IClientModifyTarget Target;

	public List<string> PerformanceTag;
}
