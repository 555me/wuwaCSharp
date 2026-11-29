using System;
using UnrealEngine;

public class GameplayCueBeamCommonItem
{
	private USplineComponent? SplineInternal;

	private int CurrentSplinePointCount;

	private bool IsActive;

	public FVectorDouble[]? CurrentPoints;

	private readonly ABaseCharacter Owner;

	public readonly string Path;

	private Action<UNiagaraComponent>? OnNiagaraReady;

	private GameplayCueBeamCommonItem(ABaseCharacter owner, string path)
	{
		Owner = owner;
		Path = path;
	}

	public static GameplayCueBeamCommonItem Spawn(ABaseCharacter owner, string path, Action<UNiagaraComponent>? onNiagaraReady = null)
	{
		GameplayCueBeamCommonItem gameplayCueBeamCommonItem = new GameplayCueBeamCommonItem(owner, path)
		{
			IsActive = true,
			OnNiagaraReady = onNiagaraReady
		};
		gameplayCueBeamCommonItem.SplineInternal = gameplayCueBeamCommonItem.SpawnBeamActor();
		return gameplayCueBeamCommonItem;
	}

	public void Tick(FVectorDouble[] points, float delta)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		CurrentPoints = points;
		((UActorComponent)SplineInternal).GetOwner().D_K2_SetActorLocation(((AActor)Owner).D_K2_GetActorLocation(), false, ref WorldGlobal.SweepHitResult, true);
		int num = points.Length;
		if (num != CurrentSplinePointCount)
		{
			RefreshSplinePoints(num);
		}
		for (int i = 0; i < num; i++)
		{
			SplineInternal.D_SetLocationAtSplinePoint(i, ref points[i], (ESplineCoordinateSpace)1, true);
		}
	}

	public void Destroy()
	{
		IsActive = false;
		USplineComponent? splineInternal = SplineInternal;
		AActor val = ((splineInternal != null) ? ((UActorComponent)splineInternal).GetOwner() : null);
		if (val != null)
		{
			ActorSystem.Instance.Put("GameplayCueBeamCommonItem.Destroy", val, (TClearFunction)null);
		}
	}

	public AActor GetOwner()
	{
		return ((UActorComponent)SplineInternal).GetOwner();
	}

	private USplineComponent SpawnBeamActor()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		AActor actor = ActorSystem.Instance.Get(AActor.StaticClass(), ((AActor)Owner).D_GetTransform(), (AActor)null, true);
		UActorComponent val = actor.AddComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(USplineComponent.StaticClass()), false, ref MathUtils.Instance.DefaultTransform, false, default(FName));
		USplineComponent splineComponent = (USplineComponent)(object)((val is USplineComponent) ? val : null);
		splineComponent.ClearSplinePoints(true);
		ResourceSystem.Instance.LoadAsync<UNiagaraSystem>(Path, (Action<UNiagaraSystem, string>)((UNiagaraSystem? effectObject, string _) =>
		{
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			if (IsActive && effectObject != null && ((UnrealObject)effectObject).IsValid())
			{
				AActor val2 = actor;
				if (val2 != null && ((UnrealObject)val2).IsValid())
				{
					UActorComponent val3 = actor.AddComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UNiagaraComponent.StaticClass()), false, ref MathUtils.Instance.DefaultTransform, false, default(FName));
					UNiagaraComponent val4 = (UNiagaraComponent)(object)((val3 is UNiagaraComponent) ? val3 : null);
					if (val4 != null)
					{
						val4.SetAsset(effectObject, true);
						OnNiagaraReady?.Invoke(val4);
						UKuroRenderingRuntimeBPPluginBPLibrary.SetNiagaraSplineComponent(val4, "NewSpline", splineComponent);
					}
				}
			}
		}), 100, "js_undefined");
		return splineComponent;
	}

	private void RefreshSplinePoints(int newSplinePointCount)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected Obj, but got Unknown
		if (newSplinePointCount > CurrentSplinePointCount)
		{
			for (int i = 0; i < newSplinePointCount - CurrentSplinePointCount; i++)
			{
				int num = CurrentSplinePointCount + i;
				FSplinePoint val = new FSplinePoint
				{
					InputKey = num,
					Scale = Vector.OneVector,
					Type = TEnumAsByte<ESplinePointType>.op_Implicit((ESplinePointType)0)
				};
				SplineInternal.AddPoint(ref val, true);
			}
		}
		else
		{
			for (int num2 = CurrentSplinePointCount - 1; num2 >= newSplinePointCount; num2--)
			{
				SplineInternal.RemoveSplinePoint(num2, true);
			}
		}
		CurrentSplinePointCount = newSplinePointCount;
	}
}
