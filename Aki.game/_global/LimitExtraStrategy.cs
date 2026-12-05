using System;

public class LimitExtraStrategy : ILimitStrategy
{
	public IValidationResult<ELimitReason> CheckLimit(ILimitContext ctx)
	{
		Log.Instance.Warn((ELogModule)45, (ELogAuthor)108, "[LimitExtraStrategy.CheckLimit] P3-2 stub:dungeonId={DungeonId} 默认放行", new ReadOnlySpan<(string, object)>(("{DungeonId}", (object)ctx.DungeonId)));
		return FormationLimitResult.Ok();
	}
}
