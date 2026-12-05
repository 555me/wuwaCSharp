using System;
using Aki.Config;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Effect;
using CSharpScript.Game.NewWorld.Pawn.Component;
using CSharpScript.Game.Utils;
using UnrealEngine;

public class GameplayCueEffect : GameplayCueMagnitude
{
	private const float RATE = 50f;

	private const float VOLUME_MIN = 5f;

	private const float VOLUME_MAX = 60f;

	public int EffectViewHandle;

	protected USkeletalMeshComponent? TargetMesh;

	protected FName TargetSocket;

	private CharacterWeapon? TargetCharacterWeapon;

	protected Transform? RelativeTransform;

	protected bool IsSeekNeedProcess;

	protected readonly Transform SocketTransform = Transform.Create();

	protected readonly Transform TargetTransform = Transform.Create();

	protected ETimeScaleType EffectTimeScaleType;

	protected bool IsInitScaleEffect;

	protected FVectorDouble OriginScale;

	protected bool IsListenScaleChanged;

	public bool IsForceRecycle;

	protected override void OnInit()
	{
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		base.OnInit();
		if (IsInstant && CueConfig.Magni != 0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("BuffId", BuffId);
			buffer[1] = ("CueId", CueConfig.Id);
			instance.Error((ELogModule)35, (ELogAuthor)29, "瞬间型Buff特效不能应用特效幅度，因为瞬间型Buff特效依赖特效自身管理生命周期", (ReadOnlySpan<(string, object)>)buffer);
		}
		Vector value = CueConfig.Location.Value;
		Vector value2 = CueConfig.Rotation.Value;
		Vector value3 = CueConfig.Scale.Value;
		FVector val = new FVector(value.X, value.Y, value.Z);
		FRotator val2 = new FRotator(value2.X, value2.Y, value2.Z);
		FVector val3 = new FVector(value3.X, value3.Y, value3.Z);
		RelativeTransform = Transform.Create((IQuat)(object)val2.Quaternion(), (IVector)(object)val, (IVector)(object)val3);
		ApplyRelativeTransformOverride(InitCueParam.RelativePositionOverride, InitCueParam.RelativeRotationOverride, InitCueParam.ScaleOverride);
		if (CueConfig.ParametersLength == 0 || CueConfig.Parameters(0) != "0")
		{
			IsSeekNeedProcess = true;
		}
		else
		{
			IsSeekNeedProcess = false;
		}
	}

	protected override void OnTick(float delta)
	{
		base.OnTick(delta);
	}

	protected override void OnCreate()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		SetTargetMeshAndSocket();
		EffectViewHandle = EffectSystem.Instance.SpawnEffect((UObject?)(object)GlobalData.World, new Nullable(RelativeTransform.ToUeTransform()), GetPath(), "[GameplayCueEffect.OnCreate]", CreateEffectContext(), EEffectType.Fight, (int handle) =>
		{
			BeginCallback?.Invoke();
			if (UseMagnitude())
			{
				EffectSystem.Instance.FreezeHandle(handle, freeze: true);
			}
		});
		if (IsValidEffect())
		{
			EffectTimeScaleType = GetEffectTimeScaleType();
			CueComp.AddCueEffectToSet(EffectViewHandle, EffectTimeScaleType, (ECueHideRule)CueConfig.HideRule);
			AttachEffect();
			AddFinishCallback();
			base.OnCreate();
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		if (EffectSystem.Instance.IsValid(EffectViewHandle))
		{
			EffectSystem.Instance.SetTimeScale(EffectViewHandle, 1f);
			switch ((ECueEndRule)CueConfig.EndRule)
			{
			case ECueEndRule.Recycle:
				EffectSystem.Instance.StopEffectById(EffectViewHandle, "[GameplayCueEffect.OnDestroy]", immediately: true);
				break;
			case ECueEndRule.End:
				ListenForeverTimeScale();
				EffectSystem.Instance.StopEffectById(EffectViewHandle, "[GameplayCueEffect.OnDestroy]", IsForceRecycle);
				break;
			case ECueEndRule.Continue:
				EffectSystem.Instance.FreezeHandle(EffectViewHandle, freeze: false);
				ListenForeverTimeScale();
				EffectSystem.Instance.StopEffectById(EffectViewHandle, "[GameplayCueEffect.OnDestroy]", IsForceRecycle);
				break;
			}
		}
		if (CueConfig.Comp == 2)
		{
			TargetCharacterWeapon?.RemoveBuffEffect(EffectViewHandle);
			RemoveWeaponRefreshListener();
		}
		if (IsListenScaleChanged)
		{
			RemoveMorphTypeChangedListener();
		}
	}

	protected override void OnSetMagnitude(float normalizedValue)
	{
		if (IsSeekNeedProcess)
		{
			EffectSystem.Instance.HandleSeekToTimeWithProcess(EffectViewHandle, normalizedValue, seekContinue: true);
		}
		else
		{
			EffectSystem.Instance.HandleSeekToTime(EffectViewHandle, normalizedValue, autoLoop: true);
		}
	}

	public override void OnChangeRole(EntityHandle newEntityHandle)
	{
		base.OnChangeRole(newEntityHandle);
		RefreshEffectStatus(onChangeRole: true);
	}

	public void SyncMagnitude(GameplayCueEffect cueRef)
	{
		float passTime = EffectSystem.Instance.GetPassTime(cueRef.EffectViewHandle);
		EffectSystem.Instance.HandleSeekToTime(EffectViewHandle, passTime, autoLoop: true);
	}

	protected virtual void RefreshEffectStatus(bool onChangeRole)
	{
		SetTargetMeshAndSocket();
		AttachEffect(onChangeRole);
		EffectSystem.Instance.AttachSkeletalMesh(EffectViewHandle, CreateEffectContext());
	}

	protected virtual void AttachEffect(bool onChangeRole = false)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		OneOf<KuroEffectActorHandle, AActor> effectActor = EffectSystem.Instance.GetEffectActor(EffectViewHandle);
		if (CueConfig.Comp == 1 || CueConfig.Comp == 2)
		{
			ScaleEffect(effectActor);
			effectActor.K2_AttachToComponent((USceneComponent?)(object)TargetMesh, TargetSocket, (EAttachmentRule)(byte)CueConfig.LocRule, (EAttachmentRule)(byte)CueConfig.RotaRule, (EAttachmentRule)(byte)CueConfig.SclRule, bWeldSimulatedBodies: false);
			if (CueConfig.Comp == 2)
			{
				TargetCharacterWeapon?.AddBuffEffect(EffectViewHandle);
			}
		}
		else if (!onChangeRole)
		{
			Transform socketTransform = SocketTransform;
			FTransformDouble val = ((USceneComponent)TargetMesh).D_GetSocketTransform(TargetSocket, (ERelativeTransformSpace)0);
			socketTransform.FromUeTransform(ref val);
			RelativeTransform.ComposeTransforms(SocketTransform, TargetTransform);
			effectActor.D_K2_SetActorTransform(TargetTransform.ToUeTransform(), bSweep: false, ref WorldGlobal.SweepHitResult, bTeleport: true);
		}
	}

	protected virtual void SetTargetMeshAndSocket()
	{
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		if (CueConfig.Comp == 2)
		{
			TargetCharacterWeapon = GetCharacterWeapon();
			CharacterWeapon? targetCharacterWeapon = TargetCharacterWeapon;
			bool? flag;
			if (targetCharacterWeapon == null)
			{
				flag = null;
			}
			else
			{
				UMeshComponent mesh = targetCharacterWeapon.Mesh;
				flag = ((mesh != null) ? new bool?(((UnrealObject)mesh).IsValid()) : ((bool?)null));
			}
			bool? flag2 = flag;
			bool valueOrDefault = flag2 == true;
			UMeshComponent obj = TargetCharacterWeapon?.Mesh;
			USkeletalMeshComponent val = (USkeletalMeshComponent)(object)((obj is USkeletalMeshComponent) ? obj : null);
			if ((val != null) & valueOrDefault)
			{
				TargetMesh = val;
			}
			else
			{
				TargetMesh = null;
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer = default;
				buffer[0] = ("CueId", CueConfig.Id);
				buffer[1] = ("CharacterWeapon", TargetCharacterWeapon != null);
				ref(string, object) reference = ref buffer[2];
				object item;
				if (!valueOrDefault)
				{
					item = "";
				}
				else
				{
					CharacterWeapon? targetCharacterWeapon2 = TargetCharacterWeapon;
					if (targetCharacterWeapon2 == null)
					{
						item = null;
					}
					else
					{
						UMeshComponent mesh2 = targetCharacterWeapon2.Mesh;
						item = ((mesh2 != null) ? ((UnrealUObject)mesh2).GetName() : null);
					}
				}
				reference = ("Weapon", item);
				buffer[3] = ("IsValid", valueOrDefault);
				instance.Info((ELogModule)77, (ELogAuthor)17, "GameplayCueEffect.SetTargetMeshAndSocket, 找不到武器Mesh或者武器Mesh不是SkeletalMeshComponent", (ReadOnlySpan<(string, object)>)buffer);
			}
		}
		else
		{
			TargetMesh = GetAttachedComponent();
		}
		TargetSocket = FNameUtil.GetDynamicFName(CueConfig.Socket).Value;
		USkeletalMeshComponent? targetMesh = TargetMesh;
		if (targetMesh == null || !((USceneComponent)targetMesh).DoesSocketExist(TargetSocket))
		{
			TargetSocket = CharacterNameDefines.Instance.ROOT;
			if (CueConfig.Comp == 2)
			{
				AddWeaponRefreshListener();
			}
		}
		string socketNameOverride = InitCueParam.SocketNameOverride;
		if (socketNameOverride == null)
		{
			return;
		}
		Nullable dynamicFName = FNameUtil.GetDynamicFName(socketNameOverride);
		if (dynamicFName.HasValue)
		{
			USkeletalMeshComponent? targetMesh2 = TargetMesh;
			if (targetMesh2 != null && ((USceneComponent)targetMesh2).DoesSocketExist(dynamicFName.Value))
			{
				TargetSocket = dynamicFName.Value;
				return;
			}
		}
		Log instance2 = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
		buffer2[0] = ("CueId", CueConfig.Id);
		buffer2[1] = ("SocketOverride", socketNameOverride);
		instance2.Warn((ELogModule)77, (ELogAuthor)104, "[FxEmote] 覆盖挂点不存在于目标Mesh，保持原挂点", (ReadOnlySpan<(string, object)>)buffer2);
	}

	public override void OnGameplayCueEffectOverride(IGameplayCueEffectOverride @override)
	{
		if (@override.SocketName != null)
		{
			SetSocketAndReattach(@override.SocketName);
		}
		if (@override.RelativePosition.HasValue || @override.RelativeRotation.HasValue || @override.Scale.HasValue)
		{
			ApplyRelativeTransformOverride(@override.RelativePosition, @override.RelativeRotation, @override.Scale);
			AttachEffect();
		}
	}

	private void ApplyRelativeTransformOverride(Nullable position, Nullable rotation, Nullable scale)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		if (RelativeTransform != null)
		{
			if (position.HasValue)
			{
				RelativeTransform.SetLocation((IVector)(object)Vector.Create((double)position.Value.X, (double)position.Value.Y, (double)position.Value.Z));
			}
			if (rotation.HasValue)
			{
				FRotator val = new FRotator(rotation.Value.X, rotation.Value.Y, rotation.Value.Z);
				RelativeTransform.SetRotation((IQuat)(object)val.Quaternion());
			}
			if (scale.HasValue)
			{
				RelativeTransform.SetScale3D((IVector)(object)Vector.Create((double)scale.Value.X, (double)scale.Value.Y, (double)scale.Value.Z));
			}
		}
	}

	public void SetSocketAndReattach(string socketName)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (TargetMesh != null)
		{
			Nullable dynamicFName = FNameUtil.GetDynamicFName(socketName);
			if (dynamicFName.HasValue && ((USceneComponent)TargetMesh).DoesSocketExist(dynamicFName.Value))
			{
				TargetSocket = dynamicFName.Value;
			}
			else
			{
				TargetSocket = CharacterNameDefines.Instance.ROOT;
			}
			AttachEffect();
		}
	}

	protected virtual SkeletalMeshEffectContext CreateEffectContext()
	{
		return new SkeletalMeshEffectContext
		{
			SkeletalMeshComp = TargetMesh,
			EntityId = EntityHandle.Id
		};
	}

	private void ListenForeverTimeScale()
	{
		WorldEntity? entity = EntityHandle.Entity;
		PawnTimeScaleComponent pawnTimeScaleComponent = ((entity != null) ? ((Entity)entity).GetComponent<PawnTimeScaleComponent>() : null);
		if (!(!(EntityComponent)(object)pawnTimeScaleComponent) && EffectTimeScaleType == ETimeScaleType.FollowEntity)
		{
			EffectUtil.ListenForeverTimeScale(EffectViewHandle, pawnTimeScaleComponent);
		}
	}

	private USkeletalMeshComponent? GetAttachedComponent()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		if (!((UnrealObject)ActorInternal).IsValid())
		{
			return null;
		}
		if (CueConfig.CompName == "Mesh")
		{
			return ((ACharacter)ActorInternal).Mesh;
		}
		Enumerator<UActorComponent> enumerator = ((AActor)ActorInternal).K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(UMeshComponent.StaticClass())).GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				UActorComponent current = enumerator.Current;
				USkeletalMeshComponent val = (USkeletalMeshComponent)(object)((current is USkeletalMeshComponent) ? current : null);
				if (val != null && ((UnrealUObject)current).GetName() == CueConfig.CompName)
				{
					return val;
				}
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		Log.Instance.Error((ELogModule)35, (ELogAuthor)29, "Cue信息错误！或者无法找到合适的组件", new ReadOnlySpan<(string, object)>(("CueId", (object)CueConfig.Id)));
		return null;
	}

	private CharacterWeaponComponent? GetWeaponComponent()
	{
		if (!((UnrealObject)ActorInternal).IsValid() || CueConfig.Comp != 2)
		{
			return null;
		}
		WorldEntity? entity = EntityHandle.Entity;
		CharacterWeaponComponent characterWeaponComponent = ((entity != null) ? ((Entity)entity).GetComponent<CharacterWeaponComponent>() : null);
		if (characterWeaponComponent == null || !((EntityComponent)characterWeaponComponent).Valid)
		{
			return null;
		}
		return characterWeaponComponent;
	}

	private CharacterWeapon? GetCharacterWeapon()
	{
		if (!((UnrealObject)ActorInternal).IsValid() || CueConfig.Comp != 2)
		{
			return null;
		}
		CharacterWeaponComponent weaponComponent = GetWeaponComponent();
		if (weaponComponent == null)
		{
			return null;
		}
		CharacterWeaponMesh weaponMesh = weaponComponent.GetWeaponMesh();
		if (weaponMesh == null)
		{
			return null;
		}
		if (!int.TryParse(CueConfig.CompName.Replace("WeaponCase", ""), out var result))
		{
			return null;
		}
		if (result < 0 || result >= weaponMesh.CharacterWeapons.Length)
		{
			return null;
		}
		return weaponMesh.CharacterWeapons[result];
	}

	private void ScaleEffect(OneOf<KuroEffectActorHandle, AActor> effectActor)
	{
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		float num = CueConfig.TargetScaleUp(0);
		float num2 = CueConfig.TargetScaleUp(1);
		if (num >= num2)
		{
			return;
		}
		if (!IsInitScaleEffect)
		{
			IsInitScaleEffect = true;
			OriginScale = effectActor.D_GetActorScale3D();
			WorldEntity? entity = EntityHandle.Entity;
			if (entity != null && ((Entity)entity).GetComponent<CharacterMorphComponent>()?.IsEnableMorph() == true)
			{
				IsListenScaleChanged = true;
				AddMorphTypeChangedListener();
			}
		}
		FVector val = new FVector();
		FVector val2 = new FVector();
		float num3 = 0f;
		UKismetSystemLibrary.GetComponentBounds((USceneComponent)(object)TargetMesh, ref val, ref val2, ref num3);
		float num4 = val2.X / 50f * val2.Y / 50f * val2.Z / 50f;
		num4 = MathUtils.Instance.Clamp(num4, 5f, 60f);
		float num5 = (num4 - 5f) / 55f * (num2 - num) + num;
		effectActor.D_SetActorScale3D((ref OriginScale) * (double)num5);
	}

	private bool IsValidEffect()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if (!EffectSystem.Instance.IsValid(EffectViewHandle))
		{
			return false;
		}
		if (!EffectSystem.Instance.GetEffectActor(EffectViewHandle).IsValid())
		{
			return false;
		}
		return true;
	}

	private void AddFinishCallback()
	{
		if (EndCallback != null && !IsInstant)
		{
			EffectSystem.Instance.AddFinishCallback(EffectViewHandle, (int _) =>
			{
				EndCallback?.Invoke();
			});
		}
	}

	private ETimeScaleType GetEffectTimeScaleType()
	{
		if (BuffHandleId > 0)
		{
			WorldEntity? entity = EntityHandle.Entity;
			IActiveBuff activeBuff = ((entity != null) ? ((Entity)entity).GetComponent<BaseBuffComponent>() : null)?.GetBuffByHandle(BuffHandleId);
			if (activeBuff == null)
			{
				return ETimeScaleType.FollowEntity;
			}
			Entity? instigator = activeBuff.GetInstigator();
			if (((instigator == null) ? ((bool?)null) : instigator.GetComponent<CreatureDataComponent>()?.IsRole()) != true)
			{
				return ETimeScaleType.FollowEntity;
			}
			return ETimeScaleType.ImmuneForeverTimeScale;
		}
		return ETimeScaleType.FollowEntity;
	}

	private void AddWeaponRefreshListener()
	{
		if (!IsInstant)
		{
			WorldEntity entity = EntityHandle.Entity;
			if (entity != null && ((ObjectBase)entity).Valid && !EventSystem.Instance.HasWithTarget((object)entity, EEventName.CharacterWeaponLoaded, (Delegate)new Action<string>(OnCharacterWeaponLoaded)))
			{
				EventSystem.Instance.AddWithTarget<string>(entity, EEventName.CharacterWeaponLoaded, OnCharacterWeaponLoaded);
			}
		}
	}

	private void RemoveWeaponRefreshListener()
	{
		WorldEntity entity = EntityHandle.Entity;
		if (entity != null && EventSystem.Instance.HasWithTarget((object)entity, EEventName.CharacterWeaponLoaded, (Delegate)new Action<string>(OnCharacterWeaponLoaded)))
		{
			EventSystem.Instance.RemoveWithTarget<string>(entity, EEventName.CharacterWeaponLoaded, OnCharacterWeaponLoaded);
		}
	}

	private void OnCharacterWeaponLoaded(string weaponCaseName)
	{
		USkeletalMeshComponent? targetMesh = TargetMesh;
		if (targetMesh == null || !((UnrealObject)targetMesh).IsValid())
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray5<(string, object)> buffer = default;
			buffer[0] = ("CueId", CueConfig.Id);
			buffer[1] = ("CompName", CueConfig.CompName);
			buffer[2] = ("WeaponCaseName", weaponCaseName);
			buffer[3] = ("TargetMesh", TargetMesh);
			ref(string, object) reference = ref buffer[4];
			USkeletalMeshComponent? targetMesh2 = TargetMesh;
			reference = ("IsValid", (targetMesh2 != null) ? new bool?(((UnrealObject)targetMesh2).IsValid()) : ((bool?)null));
			instance.Info((ELogModule)35, (ELogAuthor)68, "GameplayCueEffect.OnCharacterWeaponLoaded, TargetMesh已无效", (ReadOnlySpan<(string, object)>)buffer);
		}
		else if (!(((UnrealUObject)TargetMesh).GetName() != weaponCaseName))
		{
			SetTargetMeshAndSocket();
			AttachEffect();
			RemoveWeaponRefreshListener();
		}
	}

	private void AddMorphTypeChangedListener()
	{
		if (!IsInstant)
		{
			WorldEntity entity = EntityHandle.Entity;
			if (entity != null && ((ObjectBase)entity).Valid && !EventSystem.Instance.HasWithTarget((object)entity, EEventName.OnCharacterMorphTypeChanged, (Delegate)new Action<Entity, EMorphType, EMorphType>(OnCharacterMorphTypeChanged)))
			{
				EventSystem.Instance.AddWithTarget<Entity, EMorphType, EMorphType>(entity, EEventName.OnCharacterMorphTypeChanged, OnCharacterMorphTypeChanged);
			}
		}
	}

	private void RemoveMorphTypeChangedListener()
	{
		WorldEntity entity = EntityHandle.Entity;
		if (entity != null && EventSystem.Instance.HasWithTarget((object)entity, EEventName.OnCharacterMorphTypeChanged, (Delegate)new Action<Entity, EMorphType, EMorphType>(OnCharacterMorphTypeChanged)))
		{
			EventSystem.Instance.RemoveWithTarget<Entity, EMorphType, EMorphType>(entity, EEventName.OnCharacterMorphTypeChanged, OnCharacterMorphTypeChanged);
		}
	}

	private void OnCharacterMorphTypeChanged(Entity entity, EMorphType morphType, EMorphType oldMorphType)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		OneOf<KuroEffectActorHandle, AActor> effectActor = EffectSystem.Instance.GetEffectActor(EffectViewHandle);
		if (effectActor.HasValue)
		{
			ScaleEffect(effectActor);
		}
	}
}
