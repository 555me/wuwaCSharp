using Aki.UniverseEditor.Interface.Fbs.Shape;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckPlayerPositionT
{
	public ECondition Type { get; set; }

	public TRangeUnion Range { get; set; }

	public bool IsOnRange { get; set; }

	public ICheckPlayerPositionT()
	{
		Type = ECondition.CompareVar;
		Range = null;
		IsOnRange = false;
	}
}
