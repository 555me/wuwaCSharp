using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISceneItemPatrolT
{
	public ESceneItemAiType Type { get; set; }

	public IConditionGroupT EnableCondition { get; set; }

	public IConditionGroupT DisableCondition { get; set; }

	public bool HideWhenDisable { get; set; }

	public ISceneItemAiPatrolByGameTimeT PatrolType { get; set; }

	public ISceneItemPatrolT()
	{
		Type = ESceneItemAiType.SceneItemPatrol;
		EnableCondition = null;
		DisableCondition = null;
		HideWhenDisable = false;
		PatrolType = null;
	}
}
