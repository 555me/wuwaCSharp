using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class AwakeEntity_SetValue
{
	public IAwakeWithTransformVar? Position;

	public bool? IsSnap;

	public List<int> EntityIds;
}
