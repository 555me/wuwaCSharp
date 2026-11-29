using AkiClient.Game.Aki.Render.RuntimeBP.Scene.KuroProjectilePathTracer;
using UnrealEngine;

public class CharacterThrowComponent : EntityComponent
{
	private BP_KuroProjectilePathTracer_C? ProjectilePathTracerInternal;

	public BP_KuroProjectilePathTracer_C? ProjectilePathTracer
	{
		get
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			if (ProjectilePathTracerInternal == null)
			{
				ProjectilePathTracerInternal = ActorSystem.Instance.Get(BP_KuroProjectilePathTracer_C.StaticClass(), MathUtils.Instance.DefaultTransformDouble, (AActor)null, true) as BP_KuroProjectilePathTracer_C;
			}
			return ProjectilePathTracerInternal;
		}
	}

	public void SetPredictProjectileInfo(bool returnValue, ref TArray<FVector> outPathPosition, FVector outLastTraceDestination, FHitResult outHit)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		ProjectilePathTracer?.SetPredictProjectileInfo(returnValue, ref outPathPosition, outLastTraceDestination, outHit);
	}

	public void SetVisible(bool isShow)
	{
		ProjectilePathTracer?.SetVisible(isShow);
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		if (((CharacterThrowComponent)(object)componentTemplate).ProjectilePathTracerInternal == null)
		{
			ProjectilePathTracerInternal = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ProjectilePathTracerInternal), "ProjectilePathTracerInternal"))
		{
			return false;
		}
		return true;
	}
}
