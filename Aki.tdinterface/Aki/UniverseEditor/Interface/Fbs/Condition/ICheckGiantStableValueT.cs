using Aki.UniverseEditor.Interface.Fbs.Common;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckGiantStableValueT
{
	public ECondition Type { get; set; }

	public TGiantStableValueUnion StableValueOption { get; set; }

	public ICheckGiantStableValueT()
	{
		Type = ECondition.CompareVar;
		StableValueOption = null;
	}
}
