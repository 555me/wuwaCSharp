public class MechaActionCooperativeDisableHandler : DisableHandler<InputFunctionContext>
{
	protected override bool ShouldStop(InputFunctionContext context)
	{
		if (context.SkillId != 800078)
		{
			return false;
		}
		return GameModeModel.Instance.IsMulti;
	}
}
