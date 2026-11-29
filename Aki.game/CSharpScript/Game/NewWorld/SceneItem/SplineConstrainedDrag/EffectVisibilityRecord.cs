using System;

namespace CSharpScript.Game.NewWorld.SceneItem.SplineConstrainedDrag;

public class EffectVisibilityRecord : IEffectVisibilityRecord
{
	public required DragPlayEffectVisibilityProvider Provider { get; set; }

	public IGuidePathVisibilityHost? Attached { get; set; }

	public Action? CancelPending { get; set; }
}
