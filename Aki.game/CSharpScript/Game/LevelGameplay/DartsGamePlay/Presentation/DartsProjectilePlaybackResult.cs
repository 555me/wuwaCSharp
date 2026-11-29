namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Presentation;

public readonly struct DartsProjectilePlaybackResult(int projectileIndex, EDartsPresentationCompletionReason reason, bool hitReached, bool virtualHit)
{
	public int ProjectileIndex { get; } = projectileIndex;

	public EDartsPresentationCompletionReason Reason { get; } = reason;

	public bool HitReached { get; } = hitReached;

	public bool VirtualHit { get; } = virtualHit;
}
