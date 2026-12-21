public class MechaFunctionDisableHandler : MechaDisableHandlerBase
{
	protected override bool ShouldStop(InputFunctionContext context)
	{
		return !MechaController.Instance.CheckMechaAllowed();
	}
}
