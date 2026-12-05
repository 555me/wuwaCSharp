using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckEntitiesExistT
{
	public ECondition Type { get; set; }

	public List<int> EntityIds { get; set; }

	public bool IsExist { get; set; }

	public bool IsFinishLoading { get; set; }

	public byte NullMask { get; set; }

	public ICheckEntitiesExistT()
	{
		Type = ECondition.CompareVar;
		EntityIds = null;
		IsExist = false;
		IsFinishLoading = false;
		NullMask = 0;
	}
}
