using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISceneItemAiTypeT
{
	public ESceneItemAiType Type { get; set; }

	public IConditionGroupT EnableCondition { get; set; }

	public IConditionGroupT DisableCondition { get; set; }

	public bool HideWhenDisable { get; set; }

	public ISceneItemAiTypeT()
	{
		Type = ESceneItemAiType.SceneItemPatrol;
		EnableCondition = null;
		DisableCondition = null;
		HideWhenDisable = false;
	}
}
