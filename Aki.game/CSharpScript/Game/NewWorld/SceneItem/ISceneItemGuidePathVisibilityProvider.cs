using System;

namespace CSharpScript.Game.NewWorld.SceneItem;

public interface ISceneItemGuidePathVisibilityProvider
{
	Func<bool> IsVisible { get; set; }

	Action? OnDetached { get; set; }
}
