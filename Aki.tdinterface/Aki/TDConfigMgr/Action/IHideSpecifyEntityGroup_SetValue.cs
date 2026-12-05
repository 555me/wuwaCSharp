using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class IHideSpecifyEntityGroup_SetValue
{
	public EHideType Type;

	public List<int> EntityIds;

	public bool? ForceClean;
}
