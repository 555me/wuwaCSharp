using Aki.UniverseEditor.Interface.Fbs.Match;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IInteractAudioComponentT
{
	public bool Disabled { get; set; }

	public EInteractAudioMaterial CollisionMaterial { get; set; }

	public IAudioEventConfigT InteractEventConfig { get; set; }

	public byte NullMask { get; set; }

	public IInteractAudioComponentT()
	{
		Disabled = false;
		CollisionMaterial = EInteractAudioMaterial.GrowSolution;
		InteractEventConfig = null;
		NullMask = 0;
	}
}
