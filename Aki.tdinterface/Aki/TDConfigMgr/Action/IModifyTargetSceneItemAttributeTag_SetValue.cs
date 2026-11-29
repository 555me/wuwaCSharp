using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class IModifyTargetSceneItemAttributeTag_SetValue
{
	public EChangeEntityPrefabPerformanceType Type;

	public bool IsAddTag;

	public List<int> PerformanceTag;

	public List<int> EntityIds;
}
