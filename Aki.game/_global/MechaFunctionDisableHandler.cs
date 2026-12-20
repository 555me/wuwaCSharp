public class MechaFunctionDisableHandler : DisableHandler<InputFunctionContext>
{
	protected override bool ShouldStop(InputFunctionContext context)
	{
		return !MechaController.Instance.CheckMechaAllowed();
	}
}
