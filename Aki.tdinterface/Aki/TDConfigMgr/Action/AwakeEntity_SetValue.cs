using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class AwakeEntity_SetValue
{
	public IAwakePosType? Position;

	public bool? IsSnap;

	public List<int> EntityIds;
}
