using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IInteractPointT
{
	public int Tag { get; set; }

	public List<TInteractEffectUnion> InteractEffects { get; set; }

	public bool IsValidPoint { get; set; }

	public float ProtectTime { get; set; }

	public bool CancelRaycast { get; set; }

	public IDragInteractPointInteractionT InteractionConfig { get; set; }

	public byte NullMask { get; set; }

	public IInteractPointT()
	{
		Tag = 0;
		InteractEffects = null;
		IsValidPoint = false;
		ProtectTime = 0f;
		CancelRaycast = false;
		InteractionConfig = null;
		NullMask = 0;
	}
}
