using AkiClient.Game.Aki.Character.Input.Enum;
using AkiClient.Game.Aki.Character.Input.Structures;
using CSharpScript.Game.Input;

public class InputCache : IInputBase
{
	public SInputCommand? Command { get; set; }

	public CSharpScript.Game.Input.EInputAction Action { get; set; }

	public EInputState State { get; set; }

	public float Time { get; set; }

	public float WorldTime { get; set; }

	public int Id { get; set; }

	public float MoveInputYaw { get; set; }

	public double AccumulateTime { get; set; }

	public bool TimeOut { get; set; }

	public InputCache(CSharpScript.Game.Input.EInputAction action, EInputState state, float time, float worldTime, float accumulateTime, int id = -1, float moveInputYaw = 0f, bool timeOut = false)
	{
		Action = action;
		State = state;
		Time = time;
		WorldTime = worldTime;
		AccumulateTime = accumulateTime;
		Id = id;
		MoveInputYaw = moveInputYaw;
		TimeOut = timeOut;
	}
}
