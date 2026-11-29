using AkiClient.Game.Aki.Character.Input.Enum;
using CSharpScript.Game.Input;

public interface IInputBase
{
	CSharpScript.Game.Input.EInputAction Action { get; set; }

	EInputState State { get; set; }

	float Time { get; set; }

	int Id { get; set; }

	float MoveInputYaw { get; set; }
}
