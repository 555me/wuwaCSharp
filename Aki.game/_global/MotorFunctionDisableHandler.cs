public class MotorFunctionDisableHandler : DisableHandler<InputFunctionContext>
{
	protected override bool ShouldStop(InputFunctionContext context)
	{
		return !VehicleController.Instance.CheckMotorAllowed();
	}
}
