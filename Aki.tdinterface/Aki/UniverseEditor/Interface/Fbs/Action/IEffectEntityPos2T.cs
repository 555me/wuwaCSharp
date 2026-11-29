using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IEffectEntityPos2T
{
	public EPos2 Type { get; set; }

	public int EntityId { get; set; }

	public IVectorInfoT Offset { get; set; }

	public string AttachSocket { get; set; }

	public IEffectEntityPos2T()
	{
		Type = EPos2.Player;
		EntityId = 0;
		Offset = null;
		AttachSocket = null;
	}
}
