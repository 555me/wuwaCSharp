using CSharpScript.Game.Utils.ResponsibilityChain;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.Follow;

public class RegardAsMechaHandler : AbstractHandler<EntityHandleParameterContext>
{
	protected override bool CanHandle(EntityHandleParameterContext context)
	{
		WorldEntity? entity = context.EntityHandle.Entity;
		return ((entity == null) ? ((bool?)null) : ((Entity)entity).GetComponent<CreatureDataComponent>()?.IsMecha()) == true;
	}

	protected override void ExecuteProcessing(EntityHandleParameterContext context)
	{
		context.OutPlayerFollowerHandlerType = EPlayerFollowerHandlerType.Mecha;
	}

	protected override bool ShouldStop(EntityHandleParameterContext context)
	{
		return false;
	}

	protected override void ExecuteStopping(EntityHandleParameterContext context)
	{
	}
}
