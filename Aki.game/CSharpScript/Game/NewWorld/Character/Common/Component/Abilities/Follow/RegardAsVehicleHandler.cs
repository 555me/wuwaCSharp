using CSharpScript.Game.Utils.ResponsibilityChain;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.Follow;

public class RegardAsVehicleHandler : AbstractHandler<EntityHandleParameterContext>
{
	protected override bool CanHandle(EntityHandleParameterContext context)
	{
		return context.EntityHandle.EntityType == 10;
	}

	protected override void ExecuteProcessing(EntityHandleParameterContext context)
	{
		context.OutPlayerFollowerHandlerType = EPlayerFollowerHandlerType.Vehicle;
	}

	protected override bool ShouldStop(EntityHandleParameterContext context)
	{
		return false;
	}

	protected override void ExecuteStopping(EntityHandleParameterContext context)
	{
	}
}
