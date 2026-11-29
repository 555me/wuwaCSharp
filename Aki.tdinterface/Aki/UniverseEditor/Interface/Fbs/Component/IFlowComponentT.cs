using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IFlowComponentT
{
	public bool Disabled { get; set; }

	public IPlayFlowT InitState { get; set; }

	public byte NullMask { get; set; }

	public IFlowComponentT()
	{
		Disabled = false;
		InitState = null;
		NullMask = 0;
	}
}
