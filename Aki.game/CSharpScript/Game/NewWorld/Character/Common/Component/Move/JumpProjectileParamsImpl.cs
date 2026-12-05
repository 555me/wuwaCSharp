using CSharpScript.Game.NewWorld.Character.Common.Controller;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Move;

public class JumpProjectileParamsImpl : IJumpProjectileParams
{
	public float Length { get; set; }

	public float AllTime { get; set; }

	public float Height0 { get; set; }

	public float ProjectileA { get; set; }

	public float ProjectileB { get; set; }
}
