using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IRangeSphereT
{
	public ECondition Type { get; set; }

	public IVectorInfoT Center { get; set; }

	public int Radius { get; set; }

	public TOnlinePlayerConditionTargetUnion OnlinePlayerConditionTargetOption { get; set; }

	public List<int> RangeEntities { get; set; }

	public byte NullMask { get; set; }

	public IRangeSphereT()
	{
		Type = ECondition.CompareVar;
		Center = null;
		Radius = 0;
		OnlinePlayerConditionTargetOption = null;
		RangeEntities = null;
		NullMask = 0;
	}
}
