using System;

public class LimitElementStrategy : ILimitStrategy
{
	public IValidationResult<ELimitReason> CheckLimit(ILimitContext ctx)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("{DungeonId}", ctx.DungeonId);
		buffer[1] = ("{RoleId}", ctx.CandidateRoleId);
		instance.Warn((ELogModule)45, (ELogAuthor)108, "[LimitElementStrategy.CheckLimit] P3-2 stub:dungeonId={DungeonId} roleId={RoleId} 默认放行", (ReadOnlySpan<(string, object)>)buffer);
		return FormationLimitResult.Ok();
	}
}
