using UnrealEngine;

namespace CSharpScript.Game.Module.LevelPlay;

public class LoopVolumeRuntime
{
	public readonly AKuroLoopTeleportVolume Volume;

	public AVolume? BoundsVolume;

	public readonly Vector Center = Vector.Create();

	public readonly Vector Extent = Vector.Create();

	public float BufferDistance;

	public bool Entered;

	public bool Enabled;

	public LoopVolumeRuntime(AKuroLoopTeleportVolume volume)
	{
		Volume = volume;
	}

	public void SetEnabled(bool enabled)
	{
		Enabled = enabled;
		AKuroLoopTeleportVolume volume = Volume;
		if (volume != null && ((UnrealObject)volume).IsValid())
		{
			Volume.bEnabled = enabled;
		}
	}
}
