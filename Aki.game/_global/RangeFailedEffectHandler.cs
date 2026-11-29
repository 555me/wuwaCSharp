using CSharpScript.Game.Effect;
using CSharpScript.Game.Utils.ResponsibilityChain;

public abstract class RangeFailedEffectHandler : AbstractHandler<RangeFailedParameterContext>
{
	protected override void ExecuteStopping(RangeFailedParameterContext parameterContext)
	{
		if (EffectSystem.Instance.IsValid(parameterContext.RangeEffectHandleId))
		{
			EffectSystem.Instance.StopEffectById(parameterContext.RangeEffectHandleId, "[QuestFailedBehaviorNode.StopFailRangeEffect]", immediately: true);
		}
		parameterContext.RangeEffectHandleId = 0;
	}
}
