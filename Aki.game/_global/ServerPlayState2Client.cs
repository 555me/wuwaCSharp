using System.Collections.Generic;

public static class ServerPlayState2Client
{
	[StaticVariableRuleIgnore]
	public static readonly Dictionary<int, EPlayPointState> Map = new Dictionary<int, EPlayPointState>
	{
		[0] = EPlayPointState.Locked,
		[1] = EPlayPointState.ToBeCompleted,
		[2] = EPlayPointState.ToBeCompleted,
		[3] = EPlayPointState.Completed,
		[4] = EPlayPointState.Completed
	};
}
