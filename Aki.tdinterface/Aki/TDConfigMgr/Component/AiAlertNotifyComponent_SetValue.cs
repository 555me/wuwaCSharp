using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class AiAlertNotifyComponent_SetValue
{
	public bool? Disabled;

	public bool? EdIsLocked;

	public IExtraAiAlert ExtraAiAlert;

	public List<int>? ExcludeEntities;

	public string? AlertSound;
}
