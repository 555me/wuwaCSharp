using CSharpScript.Game.Utils.ResponsibilityChain;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.Follow;

public class RegardAsFollowShooterHandler : AbstractHandler<EntityHandleParameterContext>
{
	protected override bool CanHandle(EntityHandleParameterContext context)
	{
		return FollowUtils.IsFollowShooter(context.EntityHandle);
	}

	protected override void ExecuteProcessing(EntityHandleParameterContext context)
	{
		context.OutPlayerFollowerHandlerType = EPlayerFollowerHandlerType.FollowShooter;
	}

	protected override bool ShouldStop(EntityHandleParameterContext context)
	{
		return false;
	}

	protected override void ExecuteStopping(EntityHandleParameterContext context)
	{
	}
}
