using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IModifySelfSceneItemAttributeTagT
{
	public EChangeEntityPrefabPerformanceType Type { get; set; }

	public bool IsAddTag { get; set; }

	public List<int> PerformanceTag { get; set; }

	public IModifySelfSceneItemAttributeTagT()
	{
		Type = EChangeEntityPrefabPerformanceType.Target;
		IsAddTag = false;
		PerformanceTag = null;
	}
}
