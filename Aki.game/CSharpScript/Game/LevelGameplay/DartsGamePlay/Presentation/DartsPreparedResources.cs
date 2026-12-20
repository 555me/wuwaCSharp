namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Presentation;

public sealed class DartsPreparedResources
{
	private bool Disposed;

	public DartsProjectileMeshRepository ProjectileMeshRepository { get; }

	public DartsProjectileActorPool ProjectileActorPool { get; }

	public DartsSequenceResourceRepository SequenceRepository { get; }

	public DartsSequencePlayerRepository SequencePlayerRepository { get; }

	public DartsBubblePortraitRepository BubblePortraitRepository { get; }

	public DartsPreparedResources(DartsProjectileMeshRepository projectileMeshRepository, DartsProjectileActorPool projectileActorPool, DartsSequenceResourceRepository sequenceRepository, DartsSequencePlayerRepository sequencePlayerRepository, DartsBubblePortraitRepository bubblePortraitRepository)
	{
		ProjectileMeshRepository = projectileMeshRepository;
		ProjectileActorPool = projectileActorPool;
		SequenceRepository = sequenceRepository;
		SequencePlayerRepository = sequencePlayerRepository;
		BubblePortraitRepository = bubblePortraitRepository;
	}

	public void Dispose()
	{
		if (!Disposed)
		{
			Disposed = true;
			ProjectileActorPool.Destroy();
			ProjectileMeshRepository.Dispose();
			SequenceRepository.Dispose();
			SequencePlayerRepository.Dispose();
			BubblePortraitRepository.Dispose();
		}
	}
}
