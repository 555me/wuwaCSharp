using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class EnableEntityLookAt_SetValue
{
	public string Key;

	public IDefaultLookAtType DefaultLookAtType;

	public ICheckFlowLookAt? OverrideLookAtType;

	public List<int> EntityIds;
}
