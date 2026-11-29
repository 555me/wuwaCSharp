using Aki.UniverseEditor.Interface.Fbs.Match;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPrefabStateConfigT
{
	public int LevelTag { get; set; }

	public ESceneInteractionState SceneInteractionState { get; set; }

	public IPrefabStateConfigT()
	{
		LevelTag = 0;
		SceneInteractionState = ESceneInteractionState.State1;
	}
}
