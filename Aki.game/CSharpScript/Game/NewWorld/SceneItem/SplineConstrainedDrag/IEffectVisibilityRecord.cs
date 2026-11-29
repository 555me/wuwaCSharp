using System;

namespace CSharpScript.Game.NewWorld.SceneItem.SplineConstrainedDrag;

public interface IEffectVisibilityRecord
{
	DragPlayEffectVisibilityProvider Provider { get; set; }

	IGuidePathVisibilityHost? Attached { get; set; }

	Action? CancelPending { get; set; }
}
