using CSharpScript.Game.Common.Event;

public class RacingBetsDangoRoundStartCommand : RacingBetsCommandBase
{
	private int DangoId;

	public override ERacingBetsCommandType CommandType => ERacingBetsCommandType.DangoRoundStart;

	public void Init(int dangoId)
	{
		DangoId = dangoId;
	}

	public override void OnActive()
	{
		EventSystem.Instance.Emit(EEventName.OnRacingBetsDangoRoundStart, DangoId);
	}

	public override string LogInfo()
	{
		return "RacingBetsDangoRoundStartCommand";
	}
}
