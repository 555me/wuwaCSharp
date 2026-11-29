using System;

namespace CSharpScript.Game.NewWorld.SceneItem;

public class GuidePathVisibilityHost : IGuidePathVisibilityHost
{
	public required Action<ISceneItemGuidePathVisibilityProvider, EGuidePathProviderRemovedBehavior?> SetExternalVisibilityProvider { get; set; }

	public required Action<ISceneItemGuidePathVisibilityProvider> ClearExternalVisibilityProvider { get; set; }

	public required Action<ISceneItemGuidePathVisibilityProvider> NotifyExternalVisibilityChanged { get; set; }

	public required Func<bool> HasExternalVisibilityProvider { get; set; }
}
