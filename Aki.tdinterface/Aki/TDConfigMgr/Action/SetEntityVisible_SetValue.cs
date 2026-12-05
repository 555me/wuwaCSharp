using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class SetEntityVisible_SetValue
{
	public List<int> EntityIds;

	public bool Visible;

	public bool? PerformDestroy;
}
