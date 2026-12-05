using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class GroupAiComponent_SetValue
{
	public bool? Disabled;

	public bool? EdIsLocked;

	public List<int> Entities;

	public IGroupAiMode Option;

	public List<string>? SyncTags;
}
