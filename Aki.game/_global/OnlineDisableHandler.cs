public class OnlineDisableHandler : DisableHandler<InputFunctionContext>
{
	protected override bool ShouldStop(InputFunctionContext context)
	{
		if (context.SkillId == 800002)
		{
			return GameModeModel.Instance.IsMulti;
		}
		return false;
	}
}
