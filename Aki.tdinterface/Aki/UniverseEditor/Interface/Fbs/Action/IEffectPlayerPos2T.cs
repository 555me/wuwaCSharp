using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IEffectPlayerPos2T
{
	public EPos2 Type { get; set; }

	public IVectorInfoT Offset { get; set; }

	public string AttachSocket { get; set; }

	public IEffectPlayerPos2T()
	{
		Type = EPos2.Player;
		Offset = null;
		AttachSocket = null;
	}
}
