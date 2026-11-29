namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Presentation;

internal interface IDartsProjectileCompletionSink
{
	void OnProjectileCompleted(DartsProjectileActor projectile, int projectileIndex, int generation);
}
