using System.Collections.Generic;
using CSharpScript.Game.NewWorld.Pawn.Component;

namespace CSharpScript.Game.LevelGamePlay.ElementalCasket;

public class ElementalFieldTimeStopReaction : IElementalFieldReaction
{
	private readonly Dictionary<int, int> TimeScaleHandleMap = new Dictionary<int, int>();

	public void ExecuteEnter(EntityHandle detector, EntityHandle target)
	{
		int id = target.Id;
		if (TimeScaleHandleMap.ContainsKey(id))
		{
			return;
		}
		WorldEntity entity = target.Entity;
		BaseElementalDetectableComponent component = ((Entity)entity).GetComponent<BaseElementalDetectableComponent>();
		if (component == null || !component.IsImmuneTimeStop())
		{
			int? num = ((Entity)entity).GetComponent<PawnTimeScaleComponent>()?.SetForeverTimeScale(ETimeScaleSourceType.ElementalField, 0f);
			if (num.HasValue)
			{
				TimeScaleHandleMap[id] = num.Value;
			}
		}
	}

	public void ExecuteLeave(EntityHandle detector, EntityHandle target)
	{
		int id = target.Id;
		if (TimeScaleHandleMap.TryGetValue(id, out var value))
		{
			((Entity)target.Entity).GetComponent<PawnTimeScaleComponent>()?.RemoveForeverTimeScale(value);
			TimeScaleHandleMap.Remove(id);
		}
	}
}
