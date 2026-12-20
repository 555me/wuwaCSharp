using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class IInteractPoint_SetValue
{
	public int Tag;

	public List<IInteractEffect> InteractEffects;

	public bool IsValidPoint;

	public float? ProtectTime;

	public bool? CancelRaycast;

	public IDragInteractPointInteraction? InteractionConfig;

	public bool? IsResetObjectAfterInteract;
}
