namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Presentation;

internal readonly struct DartsProjectilePresentationRequest(EDartsSide owner, int projectileIndex, DartsBoardLocal boardLocal, EDartsProjectileLifetime lifetime)
{
	public EDartsSide Owner { get; } = owner;

	public int ProjectileIndex { get; } = projectileIndex;

	public DartsBoardLocal BoardLocal { get; } = boardLocal;

	public EDartsProjectileLifetime Lifetime { get; } = lifetime;
}
