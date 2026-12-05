using System;

namespace Aki.Game.NewWorld.Character.Custom.Components.Range;

public interface IExternalRangeActorShape : IRangeActorShape
{
	void RegisterExternalRangeActorLifecycleCallbacks(Action onLost, Action onRestored);

	void UnregisterExternalRangeActorLifecycleCallbacks();
}
