using System;
using System.Collections.Generic;
using UnrealEngine;

public class GameplayCueArcRope : GameplayCueBase
{
	private AActor? RopeActor;

	private UArcRopeComponent? ArcRopeComponent;

	private List<FName>? Sockets;

	private UNiagaraSystem? PendingNiagara;

	private bool NiagaraStarted;

	private int LoadGeneration;

	private bool IsRopeHidden;

	private TsBaseCharacter? TargetActor;

	private string TargetSocket = string.Empty;

	private FHitResult SweepHitResult;

	protected override void OnInit()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		string[] array = CueConfig.Socket.Split('#');
		Sockets = new List<FName>(array.Length);
		string[] array2 = array;
		foreach (string text in array2)
		{
			Sockets.Add(FNameUtil.GetDynamicFName(text).Value);
		}
	}

	protected override void OnCreate()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		RopeActor = CreateRopeActor();
		if (RopeActor == null)
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)102, "[ArcRope] 创建 ArcRope Actor 失败", default(ReadOnlySpan<(string, object)>));
			return;
		}
		UActorComponent componentByClass = RopeActor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UArcRopeComponent.StaticClass()));
		ArcRopeComponent = (UArcRopeComponent?)(object)((componentByClass is UArcRopeComponent) ? componentByClass : null);
		if (ArcRopeComponent == null)
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)102, "[ArcRope] 获取 ArcRopeComponent 失败", default(ReadOnlySpan<(string, object)>));
			return;
		}
		IsActive = true;
		LoadGeneration++;
		LoadDataAssetAndSetup();
	}

	protected override void OnTick(float delta)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		if (ArcRopeComponent == null || PendingNiagara == null)
		{
			return;
		}
		if (((AActor)ActorInternal).bHidden)
		{
			SetRopeVisible(visible: false);
			return;
		}
		RefreshTarget();
		if (TargetActor == null)
		{
			SetRopeVisible(visible: false);
			return;
		}
		SetRopeVisible(visible: true);
		FVector meshSocketLocation = GetMeshSocketLocation(ActorInternal, Sockets?[0]);
		FVector targetPoint = GetTargetPoint(TargetActor, TargetSocket);
		UArcRopeComponent? arcRopeComponent = ArcRopeComponent;
		FVector actorForwardVector = ((AActor)ActorInternal).GetActorForwardVector();
		arcRopeComponent.SetStartDirection(ref actorForwardVector);
		UArcRopeComponent? arcRopeComponent2 = ArcRopeComponent;
		actorForwardVector = ((AActor)TargetActor).GetActorForwardVector();
		arcRopeComponent2.SetEndDirection(ref actorForwardVector);
		AActor? ropeActor = RopeActor;
		if (ropeActor != null)
		{
			ropeActor.D_K2_SetActorLocation(new FVectorDouble((double)meshSocketLocation.X, (double)meshSocketLocation.Y, (double)meshSocketLocation.Z), false, ref SweepHitResult, false);
		}
		if (!NiagaraStarted)
		{
			NiagaraStarted = true;
			ArcRopeComponent.SetupNiagara(PendingNiagara, ref meshSocketLocation, ref targetPoint);
		}
		else
		{
			ArcRopeComponent.SetEndpoints(ref targetPoint, ref meshSocketLocation);
		}
	}

	protected override void OnDestroy()
	{
		IsActive = false;
		NiagaraStarted = false;
		PendingNiagara = null;
		LoadGeneration++;
		IsRopeHidden = false;
		TargetActor = null;
		TargetSocket = string.Empty;
		if (RopeActor != null)
		{
			ActorSystem.Instance.Put("GameplayCueArcRope.Destroy", RopeActor, (TClearFunction)null);
			RopeActor = null;
		}
		ArcRopeComponent = null;
	}

	public new static bool IsSingleInstance()
	{
		return false;
	}

	private AActor? CreateRopeActor()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		AActor val = ActorSystem.Instance.Get(AActor.StaticClass(), MathUtils.Instance.DefaultTransformDouble, (AActor)null, true);
		if (val == null)
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)102, "[ArcRope] ActorSystem.Get 返回空", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		if (!(val.AddComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UArcRopeComponent.StaticClass()), false, ref MathUtils.Instance.DefaultTransform, false, default(FName)) is UArcRopeComponent))
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)102, "[ArcRope] AddComponentByClass(ArcRopeComponent) 返回空", default(ReadOnlySpan<(string, object)>));
			ActorSystem.Instance.Put("GameplayCueArcRope.CreateFailed", val, (TClearFunction)null);
			return null;
		}
		return val;
	}

	private void LoadDataAssetAndSetup()
	{
		UArcRopeComponent comp = ArcRopeComponent;
		if (comp == null)
		{
			return;
		}
		int generation = LoadGeneration;
		string daPath = GetPath();
		if (string.IsNullOrEmpty(daPath))
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)102, "[ArcRope] CueConfig.Path 未配置 DA 路径", new ReadOnlySpan<(string, object)>(("CueId", (object)CueConfig.Id)));
			return;
		}
		ResourceSystem.Instance.LoadAsync<UArcRopeDataAsset>(daPath, (Action<UArcRopeDataAsset, string>)((UArcRopeDataAsset? dataAsset, string _) =>
		{
			if (generation == LoadGeneration && IsActive)
			{
				if (dataAsset == null || !((UnrealObject)dataAsset).IsValid())
				{
					Log.Instance.Error((ELogModule)35, (ELogAuthor)102, "[ArcRope] 加载 ArcRopeDataAsset 失败", new ReadOnlySpan<(string, object)>(("Path", (object)daPath)));
				}
				else if (((UnrealObject)comp).IsValid() && comp == ArcRopeComponent)
				{
					SetupRope(comp, dataAsset);
				}
			}
		}), 100, "js_undefined");
	}

	private void SetupRope(UArcRopeComponent rope, UArcRopeDataAsset dataAsset)
	{
		rope.ApplyDataAsset(dataAsset);
		TSoftObjectPtr<UNiagaraSystem> niagaraEffect = dataAsset.NiagaraEffect;
		string niagaraPath = ((niagaraEffect != null) ? ((FSoftObjectPtr)niagaraEffect).ToAssetPathName() : null);
		if (string.IsNullOrEmpty(niagaraPath))
		{
			Log.Instance.Warn((ELogModule)35, (ELogAuthor)102, "[ArcRope] DA 未配置 NiagaraEffect", new ReadOnlySpan<(string, object)>(("CueId", (object)CueConfig.Id)));
			return;
		}
		int generation = LoadGeneration;
		ResourceSystem.Instance.LoadAsync<UNiagaraSystem>(niagaraPath, (Action<UNiagaraSystem, string>)((UNiagaraSystem? effect, string _) =>
		{
			if (generation == LoadGeneration && IsActive)
			{
				if (effect == null || !((UnrealObject)effect).IsValid() || rope != ArcRopeComponent)
				{
					Log.Instance.Warn((ELogModule)35, (ELogAuthor)102, "[ArcRope] 加载 Niagara 失败", new ReadOnlySpan<(string, object)>(("Path", (object)niagaraPath)));
				}
				else
				{
					PendingNiagara = effect;
				}
			}
		}), 100, "js_undefined");
	}

	private void SetRopeVisible(bool visible)
	{
		if (IsRopeHidden != !visible)
		{
			IsRopeHidden = !visible;
			AActor? ropeActor = RopeActor;
			if (ropeActor != null)
			{
				ropeActor.SetActorHiddenInGame(!visible);
			}
		}
	}

	private void RefreshTarget()
	{
		EntityHandle entityHandle = null;
		string targetSocket = string.Empty;
		WorldEntity? entity = EntityHandle.Entity;
		CharacterLockOnComponent characterLockOnComponent = ((entity != null) ? ((Entity)entity).GetComponent<CharacterLockOnComponent>() : null);
		WorldEntity? entity2 = EntityHandle.Entity;
		CharacterActorComponent characterActorComponent = ((entity2 != null) ? ((Entity)entity2).GetComponent<CharacterActorComponent>() : null);
		if (characterLockOnComponent != null && characterActorComponent != null && characterActorComponent.IsAutonomousProxy)
		{
			entityHandle = characterLockOnComponent.GetCurrentTarget();
			targetSocket = characterLockOnComponent.GetCurrentTargetSocketName();
		}
		if (entityHandle != null)
		{
			WorldEntity? entity3 = entityHandle.Entity;
			if (((entity3 != null) ? new bool?(((ObjectBase)entity3).Valid) : ((bool?)null)) == true)
			{
				goto IL_00b5;
			}
		}
		WorldEntity? entity4 = EntityHandle.Entity;
		CharacterSkillComponent characterSkillComponent = ((entity4 != null) ? ((Entity)entity4).GetComponent<CharacterSkillComponent>() : null);
		if (characterSkillComponent != null)
		{
			entityHandle = characterSkillComponent.SkillTarget;
			targetSocket = characterSkillComponent.SkillTargetSocket;
		}
		goto IL_00b5;
		IL_00b5:
		object obj;
		if (entityHandle == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity5 = entityHandle.Entity;
			obj = ((entity5 == null) ? null : ((Entity)entity5).GetComponent<CharacterActorComponent>()?.Actor);
		}
		TsBaseCharacter tsBaseCharacter = (TsBaseCharacter)obj;
		if (tsBaseCharacter == null || !((UnrealObject)tsBaseCharacter).IsValid() || (object)tsBaseCharacter == ActorInternal)
		{
			TargetActor = null;
			TargetSocket = string.Empty;
		}
		else
		{
			TargetActor = tsBaseCharacter;
			TargetSocket = targetSocket;
		}
	}

	private FVector GetTargetPoint(TsBaseCharacter targetActor, string socketName)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		USkeletalMeshComponent mesh = ((ACharacter)targetActor).Mesh;
		if (mesh == null)
		{
			return ((AActor)targetActor).K2_GetActorLocation();
		}
		Nullable val = ((!string.IsNullOrEmpty(socketName)) ? FNameUtil.GetDynamicFName(socketName) : Sockets?[1]);
		if (!val.HasValue || !((USceneComponent)mesh).DoesSocketExist(val.Value))
		{
			val = CharacterNameDefines.Instance.HIT_CASE_NAME;
		}
		return ((USceneComponent)mesh).GetSocketLocation(val.Value);
	}

	private static FVector GetMeshSocketLocation(ABaseCharacter actor, Nullable socket)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		USkeletalMeshComponent mesh = ((ACharacter)actor).Mesh;
		if (socket.HasValue && mesh != null)
		{
			return ((USceneComponent)mesh).GetSocketLocation(socket.Value);
		}
		return ((AActor)actor).K2_GetActorLocation();
	}
}
