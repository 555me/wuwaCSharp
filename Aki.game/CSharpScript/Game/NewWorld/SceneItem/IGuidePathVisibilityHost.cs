using System;

namespace CSharpScript.Game.NewWorld.SceneItem;

public interface IGuidePathVisibilityHost
{
	Action<ISceneItemGuidePathVisibilityProvider, EGuidePathProviderRemovedBehavior?> SetExternalVisibilityProvider { get; set; }

	Action<ISceneItemGuidePathVisibilityProvider> ClearExternalVisibilityProvider { get; set; }

	Action<ISceneItemGuidePathVisibilityProvider> NotifyExternalVisibilityChanged { get; set; }

	Func<bool> HasExternalVisibilityProvider { get; set; }
}
