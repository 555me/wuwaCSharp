using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IActorFxEmoteOverrideConfigT
{
	public string SocketName { get; set; }

	public IVectorInfoT RelativePosition { get; set; }

	public IVectorInfoT RelativeRotation { get; set; }

	public IVectorInfoT Scale { get; set; }

	public IActorFxEmoteOverrideConfigT()
	{
		SocketName = null;
		RelativePosition = null;
		RelativeRotation = null;
		Scale = null;
	}
}
