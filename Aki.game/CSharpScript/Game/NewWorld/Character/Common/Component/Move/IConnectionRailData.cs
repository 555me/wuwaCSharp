namespace CSharpScript.Game.NewWorld.Character.Common.Component.Move;

public interface IConnectionRailData
{
	Vector RotatorFixedDirection { get; set; }

	int ConnectionNextRail { get; set; }

	float ConnectionStartDistance { get; set; }
}
