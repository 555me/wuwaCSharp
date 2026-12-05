using System;
using CSharpScript.Game.NewWorld.Character.Custom.Components;
using CSharpScript.Game.NewWorld.Character.Role.Component;
using UnrealEngine;

namespace CSharpScript.Game.Module.SeamlessTravel;

public class SeamlessTravelKeepKite
{
	private const string DEFAULT_KITE_SKELETAL_MESH_PATH = "/Game/Aki/Character/NPC/AlienNPC/Level_C/SC1Fengzheng/Model/SC1Fengzheng.SC1Fengzheng";

	private const string DEFAULT_KITE_ANIM_PATH = "/Game/Aki/Character/NPC/AlienNPC/Level_C/SC1Fengzheng/CommonAnim/SC1Fengzheng_State03_Montage.SC1Fengzheng_State03_Montage";

	private const string KITE_HOOK_BEAM_EFFECT_PATH = "/Game/Aki/Effect/Niagara/NI_Common/NS_Fx_Hook_Beam1.NS_Fx_Hook_Beam1";

	private const string KITE_HOOK_BALL_EFFECT_PATH = "/Game/Aki/Effect/Niagara/NI_Common/NS_Fx_Hook_Maodian.NS_Fx_Hook_Maodian";

	private const string KITE_HOOK_BEAM_OWNER_SOCKET = "Bip001LHand";

	private const string KITE_HOOK_BEAM_NIAGARA_ENDPOS_VAR = "end";

	private const string KITE_ACTOR_REF_NAME = "Fengzheng";

	private const int SKILL_ID_XA_KITE = 210130;

	private CharacterActorComponent? ActorComp;

	private SeamlessTravelContext? Context;

	private bool IsInitInternal;

	private bool IsActiveInternal;

	private USkeletalMesh? KiteMeshAsset;

	private UAnimationAsset? KiteAnimAsset;

	private float KiteAnimStartPos;

	private ASkeletalMeshActor? KiteActor;

	private UNiagaraSystem? BeamEffectAsset;

	private UNiagaraSystem? BallEffectAsset;

	private AActor? BeamActor;

	private AActor? BallActor;

	private UNiagaraComponent? BeamEffectNiagaraComp;

	private UNiagaraComponent? BallEffectNiagaraComp;

	private readonly Transform RelativeTransform = Transform.Create();

	private readonly Vector GravityDirect = Vector.Create();

	private string BeamEffectPath = "";

	private string BallEffectPath = "";

	private string BeamOwnerSocketName = "";

	private readonly Transform HookPointRelativeTransformToKite = Transform.Create();

	private readonly Transform KiteTransformCache = Transform.Create();

	private readonly Vector KiteHookLocationCache = Vector.Create();

	private bool? CharaMainMeshCastHiddenShadowBeforeTravel;

	private bool? CharaHuluMeshCastHiddenShadowBeforeTravel;

	private Action<bool>? InitCallback;

	public bool IsInit => IsInitInternal;

	public bool IsActive => IsActiveInternal;

	public void Init(SeamlessTravelContext context, Action<bool>? callback = null)
	{
		Log.Instance.Info((ELogModule)200, (ELogAuthor)40, "[无缝传送KeepKite] 初始化KeepKite(开始)", default(ReadOnlySpan<(string, object)>));
		ActorComp = Global.BaseCharacter?.CharacterActorComponent;
		if (ActorComp == null)
		{
			Log.Instance.Error((ELogModule)200, (ELogAuthor)40, "[无缝传送KeepKite] 初始化失败，无效的ActorComp", new ReadOnlySpan<(string, object)>(("ActorName", (object)Global.BaseCharacter)));
			callback?.Invoke(obj: false);
			return;
		}
		if (IsInit)
		{
			callback?.Invoke(obj: true);
			return;
		}
		Context = context;
		if (Context == null)
		{
			callback?.Invoke(obj: false);
			return;
		}
		BeamEffectPath = "/Game/Aki/Effect/Niagara/NI_Common/NS_Fx_Hook_Beam1.NS_Fx_Hook_Beam1";
		BallEffectPath = "/Game/Aki/Effect/Niagara/NI_Common/NS_Fx_Hook_Maodian.NS_Fx_Hook_Maodian";
		BeamOwnerSocketName = "Bip001LHand";
		InitCallback = callback;
		USkeletalMesh? kiteMeshAsset = KiteMeshAsset;
		if (kiteMeshAsset == null || !((UnrealObject)kiteMeshAsset).IsValid())
		{
			ResourceSystem.Instance.LoadAsync<USkeletalMesh>("/Game/Aki/Character/NPC/AlienNPC/Level_C/SC1Fengzheng/Model/SC1Fengzheng.SC1Fengzheng", (Action<USkeletalMesh, string>)((USkeletalMesh? asset, string _) =>
			{
				if (asset == null || !((UnrealObject)asset).IsValid())
				{
					FailInit();
				}
				else
				{
					KiteMeshAsset = asset;
					CheckInitLoadFinish();
				}
			}), 100, "SeamlessTravel");
		}
		UAnimationAsset? kiteAnimAsset = KiteAnimAsset;
		if (kiteAnimAsset == null || !((UnrealObject)kiteAnimAsset).IsValid())
		{
			ResourceSystem.Instance.LoadAsync<UAnimationAsset>("/Game/Aki/Character/NPC/AlienNPC/Level_C/SC1Fengzheng/CommonAnim/SC1Fengzheng_State03_Montage.SC1Fengzheng_State03_Montage", (Action<UAnimationAsset, string>)((UAnimationAsset? asset, string _) =>
			{
				if (asset == null || !((UnrealObject)asset).IsValid())
				{
					FailInit();
				}
				else
				{
					KiteAnimAsset = asset;
					CheckInitLoadFinish();
				}
			}), 100, "SeamlessTravel");
		}
		UNiagaraSystem? beamEffectAsset = BeamEffectAsset;
		if (beamEffectAsset == null || !((UnrealObject)beamEffectAsset).IsValid())
		{
			ResourceSystem.Instance.LoadAsync<UNiagaraSystem>(BeamEffectPath, (Action<UNiagaraSystem, string>)((UNiagaraSystem? asset, string _) =>
			{
				if (asset == null || !((UnrealObject)asset).IsValid())
				{
					FailInit();
				}
				else
				{
					BeamEffectAsset = asset;
					CheckInitLoadFinish();
				}
			}), 100, "SeamlessTravel");
		}
		UNiagaraSystem? ballEffectAsset = BallEffectAsset;
		if (ballEffectAsset == null || !((UnrealObject)ballEffectAsset).IsValid())
		{
			ResourceSystem.Instance.LoadAsync<UNiagaraSystem>(BallEffectPath, (Action<UNiagaraSystem, string>)((UNiagaraSystem? asset, string _) =>
			{
				if (asset == null || !((UnrealObject)asset).IsValid())
				{
					FailInit();
				}
				else
				{
					BallEffectAsset = asset;
					CheckInitLoadFinish();
				}
			}), 100, "SeamlessTravel");
		}
		CheckInitLoadFinish();
	}

	private void FailInit()
	{
		Action<bool>? initCallback = InitCallback;
		InitCallback = null;
		initCallback?.Invoke(obj: false);
	}

	private void SuccessInit()
	{
		Action<bool>? initCallback = InitCallback;
		InitCallback = null;
		initCallback?.Invoke(obj: true);
	}

	private void CheckInitLoadFinish()
	{
		if (IsInit)
		{
			return;
		}
		USkeletalMesh? kiteMeshAsset = KiteMeshAsset;
		if (kiteMeshAsset == null || !((UnrealObject)kiteMeshAsset).IsValid())
		{
			return;
		}
		UAnimationAsset? kiteAnimAsset = KiteAnimAsset;
		if (kiteAnimAsset == null || !((UnrealObject)kiteAnimAsset).IsValid())
		{
			return;
		}
		UNiagaraSystem? beamEffectAsset = BeamEffectAsset;
		if (beamEffectAsset != null && ((UnrealObject)beamEffectAsset).IsValid())
		{
			UNiagaraSystem? ballEffectAsset = BallEffectAsset;
			if (ballEffectAsset != null && ((UnrealObject)ballEffectAsset).IsValid())
			{
				OnInitLoadFinish();
			}
		}
	}

	private void OnInitLoadFinish()
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Expected Obj, but got Unknown
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Expected Obj, but got Unknown
		CharacterActorComponent? actorComp = ActorComp;
		if (actorComp != null)
		{
			TsBaseCharacter actor = actorComp.Actor;
			if (((actor != null) ? new bool?(((UnrealObject)actor).IsValid()) : ((bool?)null)) == true)
			{
				AActor val = ActorSystem.Instance.Get(ASkeletalMeshActor.StaticClass(), MathUtils.Instance.DefaultTransformDouble, (AActor)null, true);
				KiteActor = (ASkeletalMeshActor?)(object)((val is ASkeletalMeshActor) ? val : null);
				BeamActor = ActorSystem.Instance.Get(AActor.StaticClass(), MathUtils.Instance.DefaultTransformDouble, (AActor)null, true);
				BallActor = ActorSystem.Instance.Get(AActor.StaticClass(), MathUtils.Instance.DefaultTransformDouble, (AActor)null, true);
				ASkeletalMeshActor? kiteActor = KiteActor;
				if (kiteActor != null && ((UnrealObject)kiteActor).IsValid())
				{
					AActor? beamActor = BeamActor;
					if (beamActor != null && ((UnrealObject)beamActor).IsValid())
					{
						AActor? ballActor = BallActor;
						if (ballActor != null && ((UnrealObject)ballActor).IsValid())
						{
							USkeletalMeshComponent skeletalMeshComponent = KiteActor.GetSkeletalMeshComponent();
							if (skeletalMeshComponent == null || !((UnrealObject)skeletalMeshComponent).IsValid())
							{
								FailInit();
								return;
							}
							((USkinnedMeshComponent)skeletalMeshComponent).SetSkeletalMesh(KiteMeshAsset, true);
							skeletalMeshComponent.PlayAnimation(KiteAnimAsset, true);
							if (KiteAnimStartPos != 0f)
							{
								skeletalMeshComponent.SetPosition(KiteAnimStartPos, true);
							}
							((USkinnedMeshComponent)skeletalMeshComponent).VisibilityBasedAnimTickOption = (EVisibilityBasedAnimTickOption)0;
							((AActor)KiteActor).SetActorHiddenInGame(true);
							UActorComponent val2 = BeamActor.AddComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UNiagaraComponent.StaticClass()), false, ref MathUtils.Instance.DefaultTransform, false, default(FName));
							BeamEffectNiagaraComp = (UNiagaraComponent?)(object)((val2 is UNiagaraComponent) ? val2 : null);
							BeamEffectNiagaraComp.SetAsset(BeamEffectAsset, true);
							TimerSystem.Instance.Next((TTimerAction)((float _) =>
							{
								UKuroEffectLibrary.SetNiagaraSimulationMinDeltaTime(BeamEffectNiagaraComp, -1f);
							}), (Stat)null, (string)null);
							BeamActor.K2_AttachToComponent((USceneComponent)(object)((ACharacter)ActorComp.Actor).Mesh, FNameUtil.GetDynamicFName(BeamOwnerSocketName) ?? FNameUtil.NONE, (EAttachmentRule)2, (EAttachmentRule)2, (EAttachmentRule)2, false, true);
							BeamActor.SetActorHiddenInGame(true);
							UActorComponent val3 = BallActor.AddComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UNiagaraComponent.StaticClass()), false, ref MathUtils.Instance.DefaultTransform, false, default(FName));
							BallEffectNiagaraComp = (UNiagaraComponent?)(object)((val3 is UNiagaraComponent) ? val3 : null);
							BallEffectNiagaraComp.SetAsset(BallEffectAsset, true);
							TimerSystem.Instance.Next((TTimerAction)((float _) =>
							{
								UKuroEffectLibrary.SetNiagaraSimulationMinDeltaTime(BallEffectNiagaraComp, -1f);
								UKuroEffectLibrary.SetNiagaraFrameDeltaTime(BallEffectNiagaraComp, 1f);
							}), (Stat)null, (string)null);
							BallActor.SetActorHiddenInGame(true);
							UpdateKeepKite();
							IsInitInternal = true;
							Log.Instance.Info((ELogModule)200, (ELogAuthor)40, "[无缝传送KeepKite] 初始化KeepKite(完成)", default(ReadOnlySpan<(string, object)>));
							SuccessInit();
							return;
						}
					}
				}
				FailInit();
				return;
			}
		}
		FailInit();
	}

	public void Tick(float delta)
	{
		if (IsInit && IsActive)
		{
			UpdateKeepKite();
		}
	}

	public void UpdateKeepKite()
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		ASkeletalMeshActor? kiteActor = KiteActor;
		if (kiteActor != null && ((UnrealObject)kiteActor).IsValid())
		{
			CharacterActorComponent? actorComp = ActorComp;
			if (actorComp != null && ((UnrealObject)actorComp.Actor).IsValid())
			{
				ASkeletalMeshActor? kiteActor2 = KiteActor;
				FTransformDouble val = GetKiteTransform(KiteTransformCache).ToUeTransform();
				((AActor)kiteActor2).D_K2_SetActorTransform(ref val, false, ref WorldGlobal.SweepHitResult, true);
			}
			Vector kiteHookLocation = GetKiteHookLocation(KiteHookLocationCache);
			UNiagaraComponent? beamEffectNiagaraComp = BeamEffectNiagaraComp;
			if (beamEffectNiagaraComp != null && ((UnrealObject)beamEffectNiagaraComp).IsValid())
			{
				FVector val2 = UKismetMathLibrary.WD_WorldToLocal((UObject)(object)GlobalData.World, kiteHookLocation.ToUeVector(false));
				BeamEffectNiagaraComp.SetNiagaraVariableVec3("end", val2);
			}
			AActor? ballActor = BallActor;
			if (ballActor != null && ((UnrealObject)ballActor).IsValid())
			{
				BallActor.D_K2_SetActorLocation(kiteHookLocation.ToUeVector(false), false, ref WorldGlobal.SweepHitResult, true);
			}
		}
	}

	public void Destroy()
	{
		Log.Instance.Info((ELogModule)200, (ELogAuthor)40, "[无缝传送KeepKite] 清理KeepKite", default(ReadOnlySpan<(string, object)>));
		IsInitInternal = false;
		BeamEffectAsset = null;
		BeamEffectNiagaraComp = null;
		ActorSystem.Instance.Put("SeamlessTravelKeepKite.Destroy", BeamActor, (TClearFunction)null);
		BeamActor = null;
		BallEffectAsset = null;
		BallEffectNiagaraComp = null;
		ActorSystem.Instance.Put("SeamlessTravelKeepKite.Destroy", BallActor, (TClearFunction)null);
		BallActor = null;
		KiteMeshAsset = null;
		KiteAnimAsset = null;
		KiteAnimStartPos = 0f;
		ActorSystem.Instance.Put("SeamlessTravelKeepKite.Destroy", (AActor)(object)KiteActor, (TClearFunction)null);
		KiteActor = null;
		ActorComp = null;
		Context = null;
	}

	public void AppearEffect(Action<bool>? callback = null)
	{
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Invalid comparison between Unknown and I4
		if (!IsInit)
		{
			callback?.Invoke(obj: false);
			return;
		}
		if (IsActive)
		{
			callback?.Invoke(obj: true);
			return;
		}
		ASkeletalMeshActor? kiteActor = KiteActor;
		if (kiteActor != null && ((UnrealObject)kiteActor).IsValid())
		{
			CharacterActorComponent? actorComp = ActorComp;
			if (actorComp != null && ((UnrealObject)actorComp.Actor).IsValid())
			{
				Log.Instance.Info((ELogModule)200, (ELogAuthor)40, "[无缝传送KeepKite] 显示效果", default(ReadOnlySpan<(string, object)>));
				IsActiveInternal = true;
				RoleSceneInteractComponent component = ((EntityComponent)ActorComp).Entity.GetComponent<RoleSceneInteractComponent>();
				if (component != null && component.GetIsHooking())
				{
					GrapplingHookPointComponent? currentTarget = component.GetCurrentTarget();
					if (currentTarget != null && (int)currentTarget.GetHookInteractType().GetValueOrDefault() == 3)
					{
						WorldEntity? entity = component.GetCurrentTargetEntity().Entity;
						if (entity != null)
						{
							((Entity)entity).Disable("[无缝传送KeepKite] 隐藏风筝声骸");
						}
						component.SetIsHookEndByInterrupt(isInterrupt: true);
						((EntityComponent)ActorComp).Entity.GetComponent<CharacterSkillComponent>()?.EndSkill(210130, "[无缝传送KeepKite] 停止勾风筝技能");
					}
				}
				((AActor)KiteActor).SetActorHiddenInGame(false);
				AActor? beamActor = BeamActor;
				if (beamActor != null)
				{
					beamActor.SetActorHiddenInGame(false);
				}
				AActor? ballActor = BallActor;
				if (ballActor != null)
				{
					ballActor.SetActorHiddenInGame(false);
				}
				USkeletalMeshComponent skeletalMesh = ActorComp.SkeletalMesh;
				USkeletalMeshComponent val = ((EntityComponent)ActorComp).Entity.GetComponent<CharacterWeaponComponent>()?.Hulu;
				USkeletalMeshComponent skeletalMeshComponent = KiteActor.SkeletalMeshComponent;
				if (skeletalMesh != null && ((UnrealObject)skeletalMesh).IsValid())
				{
					CharaMainMeshCastHiddenShadowBeforeTravel = ((UPrimitiveComponent)skeletalMesh).bCastHiddenShadow;
					((UPrimitiveComponent)skeletalMesh).bCastHiddenShadow = true;
				}
				if (val != null && ((UnrealObject)val).IsValid())
				{
					CharaHuluMeshCastHiddenShadowBeforeTravel = ((UPrimitiveComponent)val).bCastHiddenShadow;
					((UPrimitiveComponent)val).bCastHiddenShadow = true;
				}
				if (skeletalMeshComponent != null && ((UnrealObject)skeletalMeshComponent).IsValid())
				{
					((UPrimitiveComponent)skeletalMeshComponent).bCastHiddenShadow = true;
				}
				UNiagaraComponent? beamEffectNiagaraComp = BeamEffectNiagaraComp;
				if (beamEffectNiagaraComp != null && ((UnrealObject)beamEffectNiagaraComp).IsValid())
				{
					((UPrimitiveComponent)BeamEffectNiagaraComp).bCastHiddenShadow = true;
				}
				UNiagaraComponent? ballEffectNiagaraComp = BallEffectNiagaraComp;
				if (ballEffectNiagaraComp != null && ((UnrealObject)ballEffectNiagaraComp).IsValid())
				{
					((UPrimitiveComponent)BallEffectNiagaraComp).bCastHiddenShadow = true;
				}
				callback?.Invoke(obj: true);
				return;
			}
		}
		callback?.Invoke(obj: false);
	}

	public void DisappearEffect(Action<bool>? callback = null)
	{
		if (!IsInit)
		{
			callback?.Invoke(obj: false);
			return;
		}
		if (!IsActive)
		{
			callback?.Invoke(obj: true);
			return;
		}
		Log.Instance.Info((ELogModule)200, (ELogAuthor)40, "[无缝传送KeepKite] 隐藏效果", default(ReadOnlySpan<(string, object)>));
		IsActiveInternal = false;
		ASkeletalMeshActor? kiteActor = KiteActor;
		if (kiteActor != null)
		{
			((AActor)kiteActor).SetActorHiddenInGame(true);
		}
		AActor? beamActor = BeamActor;
		if (beamActor != null)
		{
			beamActor.SetActorHiddenInGame(true);
		}
		AActor? ballActor = BallActor;
		if (ballActor != null)
		{
			ballActor.SetActorHiddenInGame(true);
		}
		USkeletalMeshComponent val = ActorComp?.SkeletalMesh;
		CharacterActorComponent? actorComp = ActorComp;
		USkeletalMeshComponent val2 = ((actorComp == null) ? null : ((EntityComponent)actorComp).Entity.GetComponent<CharacterWeaponComponent>()?.Hulu);
		ASkeletalMeshActor? kiteActor2 = KiteActor;
		USkeletalMeshComponent val3 = ((kiteActor2 != null) ? kiteActor2.SkeletalMeshComponent : null);
		if (val != null && ((UnrealObject)val).IsValid() && CharaMainMeshCastHiddenShadowBeforeTravel.HasValue)
		{
			((UPrimitiveComponent)val).bCastHiddenShadow = CharaMainMeshCastHiddenShadowBeforeTravel.Value;
		}
		if (val2 != null && ((UnrealObject)val2).IsValid() && CharaHuluMeshCastHiddenShadowBeforeTravel.HasValue)
		{
			((UPrimitiveComponent)val2).bCastHiddenShadow = CharaHuluMeshCastHiddenShadowBeforeTravel.Value;
		}
		if (val3 != null && ((UnrealObject)val3).IsValid())
		{
			((UPrimitiveComponent)val3).bCastHiddenShadow = false;
		}
		UNiagaraComponent? beamEffectNiagaraComp = BeamEffectNiagaraComp;
		if (beamEffectNiagaraComp != null && ((UnrealObject)beamEffectNiagaraComp).IsValid())
		{
			((UPrimitiveComponent)BeamEffectNiagaraComp).bCastHiddenShadow = false;
		}
		UNiagaraComponent? ballEffectNiagaraComp = BallEffectNiagaraComp;
		if (ballEffectNiagaraComp != null && ((UnrealObject)ballEffectNiagaraComp).IsValid())
		{
			((UPrimitiveComponent)BallEffectNiagaraComp).bCastHiddenShadow = false;
		}
		callback?.Invoke(obj: true);
	}

	public void SetInitData(Entity kiteEntity, Entity instigatorEntity)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		SceneItemActorComponent component = kiteEntity.GetComponent<SceneItemActorComponent>();
		AActor? actorInSceneInteraction = component.GetActorInSceneInteraction("Fengzheng");
		AActor? owner = component.Owner;
		FTransformDouble val = ((owner != null) ? owner.D_GetTransform() : component.ActorTransform);
		FTransformDouble val2 = ((actorInSceneInteraction != null) ? actorInSceneInteraction.D_GetTransform() : val);
		BaseActorComponent component2 = instigatorEntity.GetComponent<BaseActorComponent>();
		FTransformDouble actorTransform = component2.ActorTransform;
		Transform relativeTransform = RelativeTransform;
		FTransformDouble relativeTransform2 = val2.GetRelativeTransform(ref actorTransform);
		relativeTransform.FromUeTransform(ref relativeTransform2);
		GravityDirect.DeepCopy(component2.ActorGravityDirectProxy);
		Transform hookPointRelativeTransformToKite = HookPointRelativeTransformToKite;
		relativeTransform2 = val.GetRelativeTransform(ref val2);
		hookPointRelativeTransformToKite.FromUeTransform(ref relativeTransform2);
		ASkeletalMeshActor val3 = (ASkeletalMeshActor)(object)((actorInSceneInteraction is ASkeletalMeshActor) ? actorInSceneInteraction : null);
		if (val3 != null)
		{
			USkeletalMeshComponent skeletalMeshComponent = val3.SkeletalMeshComponent;
			KiteMeshAsset = ((skeletalMeshComponent != null) ? ((USkinnedMeshComponent)skeletalMeshComponent).SkeletalMesh : null);
			UAnimInstance val4 = ((skeletalMeshComponent != null) ? skeletalMeshComponent.GetAnimInstance() : null);
			KiteAnimAsset = (UAnimationAsset?)(object)((val4 != null) ? val4.GetCurrentActiveMontage() : null);
			KiteAnimStartPos = ((val4 != null) ? val4.Montage_GetPosition((UAnimMontage)null) : 0f);
		}
	}

	private Vector GetKiteHookLocation(Vector outLocation)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		ASkeletalMeshActor? kiteActor = KiteActor;
		if (kiteActor == null || !((UnrealObject)kiteActor).IsValid())
		{
			return outLocation;
		}
		FTransformDouble val = HookPointRelativeTransformToKite.ToUeTransform();
		FTransformDouble val2 = ((AActor)KiteActor).D_GetTransform();
		FTransformDouble val3 = (ref val) * (ref val2);
		FVectorDouble location = val3.GetLocation();
		outLocation.DeepCopy(ref location);
		return outLocation;
	}

	private Transform GetKiteTransform(Transform outTransform)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		CharacterActorComponent? actorComp = ActorComp;
		if (actorComp == null || !((UnrealObject)actorComp.Actor).IsValid())
		{
			return outTransform;
		}
		FTransformDouble val = RelativeTransform.ToUeTransform();
		FTransformDouble val2 = ((AActor)ActorComp.Actor).D_GetTransform();
		FTransformDouble val3 = (ref val) * (ref val2);
		outTransform.FromUeTransform(ref val3);
		return outTransform;
	}

	public TArray<AActor> GetSeamlessTravelActors(TArray<AActor> arr)
	{
		if (KiteActor != null)
		{
			arr.Add((AActor)(object)KiteActor);
		}
		if (BeamActor != null)
		{
			arr.Add(BeamActor);
		}
		if (BallActor != null)
		{
			arr.Add(BallActor);
		}
		return arr;
	}
}
