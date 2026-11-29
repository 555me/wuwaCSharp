using CSharpScript.Game.NewWorld.Character.Common.Controller;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Move;

public interface IJumpProjectileRailData : IRailParam, IConnectionRailData, IJumpProjectileParams
{
	float LastRate { get; set; }

	float JumpTime { get; set; }
}
