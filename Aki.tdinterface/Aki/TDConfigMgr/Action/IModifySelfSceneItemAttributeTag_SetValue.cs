using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class IModifySelfSceneItemAttributeTag_SetValue
{
	public EChangeEntityPrefabPerformanceType Type;

	public bool IsAddTag;

	public List<int> PerformanceTag;
}
