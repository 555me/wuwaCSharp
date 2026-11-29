namespace CSharpScript.Game.Module.Area.AreaFunction.Handlers;

public static class HandlerRegistration
{
	public static void RegisterAllAreaFunctionHandlers()
	{
		AreaFunctionRegistry.RegisterFunctionHandler(new AirCurrentHandler());
	}
}
