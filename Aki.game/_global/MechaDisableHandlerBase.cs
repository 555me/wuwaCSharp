public abstract class MechaDisableHandlerBase : DisableHandler<InputFunctionContext>
{
	protected override void ExecuteStopping(InputFunctionContext context)
	{
		base.ExecuteStopping(context);
		context.OutTips = MechaFunctionHelper.GetTipsTextKey(context.SkillId);
	}
}
