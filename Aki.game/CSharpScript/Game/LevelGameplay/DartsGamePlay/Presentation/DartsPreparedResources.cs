namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Presentation;

public sealed class DartsPreparedResources
{
	private bool Disposed;

	public DartsProjectileMeshRepository ProjectileMeshRepository { get; }

	public DartsProjectileActorPool ProjectileActorPool { get; }

	public DartsSequenceResourceRepository SequenceRepository { get; }

	public DartsBubblePortraitRepository BubblePortraitRepository { get; }

	public DartsPreparedResources(DartsProjectileMeshRepository projectileMeshRepository, DartsProjectileActorPool projectileActorPool, DartsSequenceResourceRepository sequenceRepository, DartsBubblePortraitRepository bubblePortraitRepository)
	{
		ProjectileMeshRepository = projectileMeshRepository;
		ProjectileActorPool = projectileActorPool;
		SequenceRepository = sequenceRepository;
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
			BubblePortraitRepository.Dispose();
		}
	}
}
