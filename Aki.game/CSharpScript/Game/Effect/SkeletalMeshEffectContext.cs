using UnrealEngine;

namespace CSharpScript.Game.Effect;

public class SkeletalMeshEffectContext : EffectContext
{
	public USkeletalMeshComponent? SkeletalMeshComp;

	public bool IsSyncEffectTimeScale;

	public bool IsSyncEventTimeToEffectTime;

	public SkeletalMeshEffectContext(int? entityId = null, UObject? sourceObject = null, bool disablePostProcess = false)
		: base(entityId, sourceObject, disablePostProcess)
	{
	}

	public override void ToKuroEffectContext(FKuroEffectContext context)
	{
		base.ToKuroEffectContext(context);
		FKuroSkeletalMeshEffectContext val = (FKuroSkeletalMeshEffectContext)(object)((context is FKuroSkeletalMeshEffectContext) ? context : null);
		if (val != null)
		{
			val.SkeletalMeshComponent = SkeletalMeshComp;
			val.IsSyncTimeDilation = IsSyncEffectTimeScale;
			val.IsSyncEventTimeToEffectTime = IsSyncEventTimeToEffectTime;
		}
	}
}
