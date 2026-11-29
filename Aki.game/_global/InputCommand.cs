using AkiClient.Game.Aki.Character.Input.Enum;
using AkiClient.Game.Aki.Character.Input.Structures;
using CSharpScript.Game.Input;

public class InputCommand : IInputBase
{
	public CSharpScript.Game.Input.EInputAction Action { get; set; }

	public EInputState State { get; set; }

	public float Time { get; set; }

	public SInputCommand Command { get; set; }

	public int Index { get; set; }

	public int Id { get; set; }

	public float MoveInputYaw { get; set; }

	public InputCommand(CSharpScript.Game.Input.EInputAction action, EInputState state, float time, SInputCommand command, int index)
	{
		Action = action;
		State = state;
		Time = time;
		Command = command;
		Index = index;
		Id = -1;
		MoveInputYaw = 0f;
	}
}
