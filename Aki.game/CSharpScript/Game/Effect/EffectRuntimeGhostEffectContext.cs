using UnrealEngine;

namespace CSharpScript.Game.Effect;

public class EffectRuntimeGhostEffectContext(int? entityId = null, UObject? sourceObject = null, bool disablePostProcess = false) : SkeletalMeshEffectContext(entityId, sourceObject, disablePostProcess)
{
	public float SpawnRate = -0f;

	public bool UseSpawnRate;

	public float SpawnInterval;

	public float GhostLifeTime = -0f;

	public bool UseBaseColorTex;

	public override void ToKuroEffectContext(FKuroEffectContext context)
	{
		base.ToKuroEffectContext(context);
		FKuroEffectRuntimeGhostEffectContext val = (FKuroEffectRuntimeGhostEffectContext)(object)((context is FKuroEffectRuntimeGhostEffectContext) ? context : null);
		if (val != null)
		{
			val.SpawnRate = SpawnRate;
			val.UseSpawnRate = UseSpawnRate;
			val.SpawnInterval = SpawnInterval;
			val.GhostLifeTime = GhostLifeTime;
			val.UseBaseColorTex = UseBaseColorTex;
		}
	}
}
