using System;

public class LimitCountStrategy : ILimitStrategy
{
	public IValidationResult<ELimitReason> CheckLimit(ILimitContext ctx)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("{DungeonId}", ctx.DungeonId);
		buffer[1] = ("{Count}", ctx.CurrentRoleIds.Count);
		instance.Warn((ELogModule)45, (ELogAuthor)108, "[LimitCountStrategy.CheckLimit] P3-2 stub:dungeonId={DungeonId} 当前 {Count} 人 默认放行", (ReadOnlySpan<(string, object)>)buffer);
		return FormationLimitResult.Ok();
	}
}
