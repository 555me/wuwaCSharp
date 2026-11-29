using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IModifyTargetSceneItemAttributeTagT
{
	public EChangeEntityPrefabPerformanceType Type { get; set; }

	public bool IsAddTag { get; set; }

	public List<int> PerformanceTag { get; set; }

	public List<int> EntityIds { get; set; }

	public IModifyTargetSceneItemAttributeTagT()
	{
		Type = EChangeEntityPrefabPerformanceType.Target;
		IsAddTag = false;
		PerformanceTag = null;
		EntityIds = null;
	}
}
