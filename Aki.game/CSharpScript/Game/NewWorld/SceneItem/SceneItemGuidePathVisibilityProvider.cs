using System;

namespace CSharpScript.Game.NewWorld.SceneItem;

public class SceneItemGuidePathVisibilityProvider : ISceneItemGuidePathVisibilityProvider
{
	public required Func<bool> IsVisible { get; set; }

	public Action? OnDetached { get; set; }
}
