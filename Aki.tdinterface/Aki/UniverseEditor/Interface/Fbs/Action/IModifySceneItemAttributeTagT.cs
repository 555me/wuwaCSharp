using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IModifySceneItemAttributeTagT
{
	public EChangeEntityPrefabPerformanceType Type { get; set; }

	public bool IsAddTag { get; set; }

	public List<int> PerformanceTag { get; set; }

	public IModifySceneItemAttributeTagT()
	{
		Type = EChangeEntityPrefabPerformanceType.Target;
		IsAddTag = false;
		PerformanceTag = null;
	}
}
