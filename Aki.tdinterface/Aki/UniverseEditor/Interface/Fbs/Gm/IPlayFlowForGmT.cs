using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public class IPlayFlowForGmT
{
	public EGmCommand Type { get; set; }

	public IPlayFlowT Flow { get; set; }

	public IPlayFlowForGmT()
	{
		Type = EGmCommand.SkipToLevelPlayNode;
		Flow = null;
	}
}
