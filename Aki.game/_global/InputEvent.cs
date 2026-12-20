using AkiClient.Game.Aki.Character.Input.Enum;
using CSharpScript.Game.Input;

public class InputEvent : IInputBase
{
	public InputCommand? Command;

	public CSharpScript.Game.Input.EInputAction Action { get; set; }

	public EInputState State { get; set; }

	public float Time { get; set; }

	public int Id { get; set; }

	public float MoveInputYaw { get; set; }

	public InputEvent(CSharpScript.Game.Input.EInputAction action, EInputState state, float time, float moveInputYaw = 0f)
	{
		Action = action;
		State = state;
		Time = time;
		Id = -1;
		MoveInputYaw = moveInputYaw;
	}
}
