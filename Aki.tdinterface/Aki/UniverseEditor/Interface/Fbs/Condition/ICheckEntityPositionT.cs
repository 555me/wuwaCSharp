using Aki.UniverseEditor.Interface.Fbs.Shape;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckEntityPositionT
{
	public ECondition Type { get; set; }

	public int EntityId { get; set; }

	public TRangeUnion Range { get; set; }

	public bool IsOnRange { get; set; }

	public ICheckEntityPositionT()
	{
		Type = ECondition.CompareVar;
		EntityId = 0;
		Range = null;
		IsOnRange = false;
	}
}
