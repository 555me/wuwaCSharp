using CSharpScript.Game.NewWorld.Common.Component;

namespace CSharpScript.Game.NewWorld.SceneItem.Common.Component;

public class SceneItemDebugComponent : EntityComponent
{
	public string GetTagDebugStrings()
	{
		return ((EntityComponent)this).Entity.GetComponent<LevelTagComponent>().GetTagDebugStrings();
	}
}
