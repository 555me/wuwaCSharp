public class PositionStateDisableHandler : DisableHandler<InputFunctionContext>
{
	protected override bool ShouldStop(InputFunctionContext context)
	{
		ECharPositionState? eCharPositionState = context.Entity.GetComponent<BaseUnifiedStateComponent>()?.PositionState;
		switch (context.SkillId)
		{
		case 800001:
		case 800003:
			if (eCharPositionState != ECharPositionState.Ground)
			{
				return eCharPositionState != ECharPositionState.Air;
			}
			return false;
		case 800002:
			return eCharPositionState != ECharPositionState.Ground;
		default:
			return false;
		}
	}
}
