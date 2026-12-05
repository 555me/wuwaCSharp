namespace CSharpScript.Game.NewWorld.Character.Common.Controller;

public class JumpProjectileParams : IJumpProjectileParams
{
	public required float Length { get; set; }

	public required float AllTime { get; set; }

	public required float Height0 { get; set; }

	public required float ProjectileA { get; set; }

	public required float ProjectileB { get; set; }
}
