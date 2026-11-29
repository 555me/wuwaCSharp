using Aki.UniverseEditor.Interface.Fbs.Common;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ILevelPlayActionContextT
{
	public string Type { get; set; }

	public EDecisionBtType DecisionBtType { get; set; }

	public byte NullMask { get; set; }

	public ILevelPlayActionContextT()
	{
		Type = null;
		DecisionBtType = EDecisionBtType.Bvb;
		NullMask = 0;
	}
}
