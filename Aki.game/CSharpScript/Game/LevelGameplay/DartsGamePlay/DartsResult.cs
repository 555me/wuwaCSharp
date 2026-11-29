namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay;

public class DartsResult
{
	[StaticVariableRuleIgnore]
	private static readonly DartsResult SuccessResult = new DartsResult
	{
		Success = true,
		Code = EDartsResultCode.Success,
		Message = ""
	};

	public required bool Success { get; init; }

	public required EDartsResultCode Code { get; init; }

	public required string Message { get; init; }

	public static DartsResult Ok()
	{
		return SuccessResult;
	}

	public static DartsValueResult<TValue> OkValue<TValue>(TValue value)
	{
		return new DartsValueResult<TValue>
		{
			Success = true,
			Code = EDartsResultCode.Success,
			Message = "",
			Value = value
		};
	}

	public static DartsResult Fail(EDartsResultCode code, string message)
	{
		return new DartsResult
		{
			Success = false,
			Code = code,
			Message = message
		};
	}

	public static DartsValueResult<TValue> FailValue<TValue>(EDartsResultCode code, string message)
	{
		return new DartsValueResult<TValue>
		{
			Success = false,
			Code = code,
			Message = message,
			Value = default
		};
	}
}
