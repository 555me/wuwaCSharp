using Aki.UniverseEditor.Interface.Fbs.Match;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPrefabEffectConfigT
{
	public int LevelTag { get; set; }

	public ESceneInteractionEffectState SceneInteractionEffectState { get; set; }

	public IPrefabEffectConfigT()
	{
		LevelTag = 0;
		SceneInteractionEffectState = ESceneInteractionEffectState.Effect0;
	}
}
