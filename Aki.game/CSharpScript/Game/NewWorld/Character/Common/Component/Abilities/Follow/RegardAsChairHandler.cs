using Aki.Game.NewWorld.Character.Common.Component.Abilities.Follow;
using CSharpScript.Game.Utils.ResponsibilityChain;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.Follow;

internal class RegardAsChairHandler : AbstractHandler<EntityHandleParameterContext>
{
	protected override bool CanHandle(EntityHandleParameterContext context)
	{
		WorldEntity? entity = context.EntityHandle.Entity;
		if (entity == null)
		{
			return false;
		}
		return ((Entity)entity).GetComponent<DecorationFollowerComponent>()?.IsChair == true;
	}

	protected override void ExecuteProcessing(EntityHandleParameterContext context)
	{
		context.OutPlayerFollowerHandlerType = EPlayerFollowerHandlerType.Chair;
	}

	protected override bool ShouldStop(EntityHandleParameterContext context)
	{
		return false;
	}

	protected override void ExecuteStopping(EntityHandleParameterContext context)
	{
	}
}
