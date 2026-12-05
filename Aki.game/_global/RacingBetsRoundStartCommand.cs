public class RacingBetsRoundStartCommand : RacingBetsCommandBase
{
	public override ERacingBetsCommandType CommandType => ERacingBetsCommandType.RoundStart;

	public override string LogInfo()
	{
		return "RacingBetsRoundStartCommand";
	}
}
