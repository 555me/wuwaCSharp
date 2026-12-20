using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Aki.Config;
using Aki.Protocol;
using Aki.TDConfigMgr.Component;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Character.Weapon.Prop.Huaxiangsan;
using AkiClient.Game.Aki.Data.Entity.Struct;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialController;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Effect;
using CSharpScript.Game.Module.AiInteraction.AiWeapon;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Skin;
using CSharpScript.Game.NewWorld.Character.Common.Component.Weapon;
using CSharpScript.Game.NewWorld.Pawn.Component;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class CharacterWeaponComponent : EntityComponent
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass111_0
	{
		public UMeshComponent weaponMesh;

		public SModelConfig modelConfig;

		public ECharacterControllerCaseType weaponCase2;

		public CharacterWeaponComponent _003C_003E4__this;

		public Action<UClass?, string> _003C_003E9__1;

		internal void _003CSetEquipWeaponModels_003Eb__0(USkeletalMesh? skeletalMesh, string _)
		{
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass111_1 CS_0024_003C_003E8__locals7 = new _003C_003Ec__DisplayClass111_1();
			CS_0024_003C_003E8__locals7.CS_0024_003C_003E8__locals1 = this;
			if (skeletalMesh == null)
			{
				return;
			}
			int numMaterials = ((UPrimitiveComponent)weaponMesh).GetNumMaterials();
			for (int i = 0; i < numMaterials; i++)
			{
				((UPrimitiveComponent)weaponMesh).SetMaterial(i, (UMaterialInterface)null);
			}
			TArray<FSkeletalMaterial> materials = skeletalMesh.Materials;
			int num = materials.Num();
			UMeshComponent val = weaponMesh;
			((USkeletalMeshComponent)((val is USkeletalMeshComponent) ? val : null)).SetAnimClass(default(UClassStackOnlyPtr));
			UMeshComponent val2 = weaponMesh;
			((USkinnedMeshComponent)((val2 is USkeletalMeshComponent) ? val2 : null)).SetSkeletalMesh(skeletalMesh, true);
			for (int j = 0; j < num; j++)
			{
				((UPrimitiveComponent)weaponMesh).SetMaterial(j, materials.Get(j).MaterialInterface);
			}
			string text = ((FSoftObjectPtr)modelConfig.动画蓝图).ToAssetPathName();
			if (text != "")
			{
				ResourceSystem.Instance.LoadAsync<UClass>(text, (Action<UClass, string>)((UClass? animInstanceClass, string text2) =>
				{
					//IL_000f: Unknown result type (might be due to invalid IL or missing references)
					if (animInstanceClass != null)
					{
						UMeshComponent val4 = weaponMesh;
						((USkeletalMeshComponent)((val4 is USkeletalMeshComponent) ? val4 : null)).SetAnimClass(animInstanceClass.ClassStackOnlyPtr);
					}
				}), 100, "js_undefined");
			}
			_003C_003E4__this.ActorComp.Actor.CharRenderingComponent.AddComponentByCase(weaponCase2, weaponMesh);
			CS_0024_003C_003E8__locals7.upgradePath = ((object)modelConfig.DA.AssetPathName/*cast due to constrained. prefix*/).ToString();
			if (CS_0024_003C_003E8__locals7.upgradePath != "None" && CS_0024_003C_003E8__locals7.upgradePath != "")
			{
				UMeshComponent val3 = weaponMesh;
				CS_0024_003C_003E8__locals7.cachedInnerMesh = ((USkinnedMeshComponent)((val3 is USkeletalMeshComponent) ? val3 : null)).SkeletalMesh;
				CS_0024_003C_003E8__locals7.weaponController = WeaponController.Instance;
				UniTaskExtensions.Forget(LoadWeaponMatDataAsync());
			}
			EventSystem.Instance.EmitWithTarget(((EntityComponent)_003C_003E4__this).Entity, EEventName.CharacterWeaponLoaded, ((UnrealUObject)weaponMesh).GetName());
			[AsyncStateMachine(typeof(_003C_003Ec__DisplayClass111_1._003C_003CSetEquipWeaponModels_003Eg__LoadWeaponMatDataAsync_007C2_003Ed))]
			UniTask LoadWeaponMatDataAsync()
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_0031: Unknown result type (might be due to invalid IL or missing references)
				_003C_003Ec__DisplayClass111_1._003C_003CSetEquipWeaponModels_003Eg__LoadWeaponMatDataAsync_007C2_003Ed obj = default;
				obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
				obj._003C_003E4__this = CS_0024_003C_003E8__locals7;
				obj._003C_003E1__state = -1;
				obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass111_1._003C_003CSetEquipWeaponModels_003Eg__LoadWeaponMatDataAsync_007C2_003Ed>(ref obj);
				return obj._003C_003Et__builder.Task;
			}
		}

		internal void _003CSetEquipWeaponModels_003Eb__1(UClass? animInstanceClass, string _)
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			if (animInstanceClass != null)
			{
				UMeshComponent val = weaponMesh;
				((USkeletalMeshComponent)((val is USkeletalMeshComponent) ? val : null)).SetAnimClass(animInstanceClass.ClassStackOnlyPtr);
			}
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass111_1
	{
		public string upgradePath;

		public WeaponController weaponController;

		public USkeletalMesh cachedInnerMesh;

		public _003C_003Ec__DisplayClass111_0 CS_0024_003C_003E8__locals1;
	}

	private const float KEEP_WEAPON_OUT_THREADHOLD = 0.1f;

	private const int WEAPON_IN_DELAY = 100;

	private const int HIDE_WEAPON_AFTER_WEAPON_IN_DELAY = 1000;

	private readonly FRotator glideRelativeRotator = new FRotator(0f, 90f, -90f);

	private readonly HashSet<int> noHideEffectWeaponIds = new HashSet<int> { 21040063, 21050063 };

	private int skinTag = GameplayTagDefine.EGameplayTagId["装备.武器.武器状态.处于幻化状态中"];

	public CharacterActorComponent? ActorComp;

	private CharacterAnimationComponent? AnimComp;

	private BaseTagComponent? TagComp;

	private CharacterAudioComponent? AudioComp;

	private CharacterUnifiedStateComponent? UnifiedStateComp;

	public USkeletalMeshComponent? Hulu;

	private int HuluId;

	private bool HideHuluConfig;

	public int HuluHideEffect;

	private bool HideHuluWhenGliding;

	public USkeletalMeshComponent? Paragliding;

	public bool ParaglidingIsOpen;

	public bool ParaglidingIsHover;

	public bool ParaglidingIsAscent;

	public USkeletalMeshComponent? SoarWing;

	public SModelConfig? SoarWingConfig;

	private int CurrentHangStateInternal = -1;

	private CharacterWeaponMesh? WeaponMesh;

	private float LerpTimeLength;

	private float CurrentLerpTime;

	private TimerHandle? WeaponInEffectDelay;

	private TimerHandle? HideWeaponAfterWeaponInDelay;

	private bool IsRole;

	private bool IsRoleOrRoleMonster;

	private readonly List<HideWeaponOrder> HideWeaponOrders = new List<HideWeaponOrder>();

	public int AiItemMarkId;

	public int AiWeaponConfigId;

	public SWeaponSocketItem? CacheAiSocketItem;

	private SWeaponSocketItem? TempSocketItem;

	private SEntityConfig? TempEntityConfig;

	private int CacheIndex;

	private int ParaglidingTag;

	private ITagTask? OnParaglidingChangedTask;

	private ITagTask? OnGlidingChangedTask;

	private ITagTask? OnGlidingHoverChangedTask;

	private ITagTask[]? OnTagExistWeaponHideTasks;

	private EHuluPositionState HuluPositionState;

	private ITagTask? OnHuluGlidingShowChangedTask;

	private ITagTask? OnHuluEffectShowChangedTask;

	private ITagTask? OnHuluShowChangedTask;

	private int? HuluShowMaterialData;

	private readonly Vector WeaponScaleVector = Vector.Create();

	private FTransformDouble HangTransform;

	private bool NoHideWeaponEffect;

	private float WeaponSwitchTime = 10f;

	private bool ShowWeaponAfterHide = true;

	public WeaponEquipInfo? WeaponEquipInfo;

	private readonly HashSet<int> GotHideTags = new HashSet<int>();

	private readonly HashSet<int> LoadSkeletalMeshHandles = new HashSet<int>();

	private readonly HashSet<long> AppliedSkinBuffIds = new HashSet<long>();

	private TimerHandle? RefreshSoarWingHandle;

	public override Type[] Dependencies => new Type[1] { typeof(CharacterActorComponent) };

	public int CurrentHangState
	{
		get
		{
			return CurrentHangStateInternal;
		}
		private set
		{
			if (CurrentHangStateInternal == value)
			{
				return;
			}
			CurrentHangStateInternal = value;
			CharacterWeaponMesh? weaponMesh = WeaponMesh;
			UpdateWeaponSceneInteractEnable((weaponMesh != null) ? ListExtensions.GetValueOrDefault<CharacterWeapon>((IReadOnlyList<CharacterWeapon>)weaponMesh.CharacterWeapons, 0) : null);
			CharacterWeaponMesh? weaponMesh2 = WeaponMesh;
			UpdateWeaponSceneInteractEnable((weaponMesh2 != null) ? ListExtensions.GetValueOrDefault<CharacterWeapon>((IReadOnlyList<CharacterWeapon>)weaponMesh2.CharacterWeapons, 1) : null);
			if (TagComp == null)
			{
				return;
			}
			if (value == 0)
			{
				if (!TagComp.HasTag(GameplayTagDefine.EGameplayTagId["装备.武器.武器状态.武器在背后挂点时"]))
				{
					TagComp.AddTag(GameplayTagDefine.EGameplayTagId["装备.武器.武器状态.武器在背后挂点时"]);
				}
			}
			else if (TagComp.HasTag(GameplayTagDefine.EGameplayTagId["装备.武器.武器状态.武器在背后挂点时"]))
			{
				TagComp.RemoveTag(GameplayTagDefine.EGameplayTagId["装备.武器.武器状态.武器在背后挂点时"]);
			}
		}
	}

	public bool HasWeapon => CurrentHangState == 1;

	public override bool NeedInitInternal => true;

	public override bool NeedClearInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedEnableInternal => true;

	public override bool NeedDisableInternal => true;

	public override bool NeedTickInternal => true;

	private void WeaponVisibleCallBack(bool tagExist, CharacterWeapon weapon)
	{
		SetWeaponVisibleByTag(weapon, tagExist, visibleWhenExist: true);
	}

	private void WeaponHiddenCallBack(bool tagExist, CharacterWeapon weapon)
	{
		SetWeaponVisibleByTag(weapon, tagExist, visibleWhenExist: false);
	}

	private void OnSelfCenteredChanged(ETimeScaleSourceType type, float timeScale, int priority)
	{
		CharacterWeapon[] characterWeapons = WeaponMesh.CharacterWeapons;
		for (int i = 0; i < characterWeapons.Length; i++)
		{
			characterWeapons[i].UpdateHideEffectStateInSelfCentered();
		}
	}

	private void OnStateInherit(Entity? other, bool notInheritMoveAndAnim)
	{
		if (other == null || !((ObjectBase)other).Valid)
		{
			OpenParagliding(bOpen: false);
			return;
		}
		CharacterWeaponComponent component = other.GetComponent<CharacterWeaponComponent>();
		ClearHideWeaponWithEffectState();
		CheckAndHangWeapons(withEffect: false);
		if (notInheritMoveAndAnim)
		{
			SetHuluPosition(EHuluPositionState.Hand);
			OpenParagliding(bOpen: false);
		}
		else
		{
			SetHuluPosition(EHuluPositionState.Hand);
			BaseTagComponent component2 = other.GetComponent<BaseTagComponent>();
			bool flag = component2.HasTag(ParaglidingTag);
			bool flag2 = TagComp.HasTag(ParaglidingTag);
			SyncParagliding(component, flag | flag2);
			if (flag && !flag2)
			{
				component2.RemoveTag(ParaglidingTag);
				TagComp.AddTag(ParaglidingTag);
			}
			component.OpenParagliding(bOpen: false);
		}
		if (SoarWing != null && component.SoarWing != null)
		{
			RefreshSoarWing();
			UAnimInstance animInstance = SoarWing.GetAnimInstance();
			if (animInstance != null)
			{
				animInstance.SyncAnimStates(component.SoarWing.GetAnimInstance());
			}
		}
	}

	private void OnParaglidingChanged(int tagId, bool tagExist)
	{
		if (tagExist && !ParaglidingIsOpen && ((EntityComponent)this).Entity.GetComponent<CharacterUnifiedStateComponent>().MoveState == ECharMoveState.Glide)
		{
			OpenParagliding(bOpen: true);
		}
	}

	private void OnGlidingChanged(int tagId, bool tagExist)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		if (tagExist || !ParaglidingIsOpen)
		{
			return;
		}
		int id = EffectSystem.Instance.SpawnEffect((UObject?)(object)ActorComp.Actor, new Nullable(((USceneComponent)((ACharacter)ActorComp.Actor).Mesh).D_GetSocketTransform(CharacterNameDefines.Instance.GLIDEING_SOCKETNAME, (ERelativeTransformSpace)1)), "/Game/Aki/Effect/EffectGroup/Common/DA_Fx_Group_Huaxiang_End.DA_Fx_Group_Huaxiang_End", "[CharacterWeaponComponent.OnGlidingChanged]", new EffectContext(((ObjectBase)((EntityComponent)this).Entity).Id));
		if (EffectSystem.Instance.IsValid(id))
		{
			OneOf<KuroEffectActorHandle, AActor> effectActor = EffectSystem.Instance.GetEffectActor(id);
			if (effectActor.IsValid())
			{
				effectActor.K2_AttachToComponent((USceneComponent?)(object)Paragliding, FNameUtil.EMPTY, (EAttachmentRule)0, (EAttachmentRule)0, (EAttachmentRule)0, bWeldSimulatedBodies: false);
			}
		}
		OpenParagliding(bOpen: false);
		TagComp.RemoveTag(ParaglidingTag);
	}

	private void OnGlidingHoverChanged(int tagId, bool tagExist)
	{
		ParaglidingIsHover = tagExist;
		if (Paragliding.GetAnimInstance() is ABP_ParaglidingBase_C aBP_ParaglidingBase_C)
		{
			aBP_ParaglidingBase_C.SetHover(tagExist);
		}
	}

	public void SetParaglidingIsAscent(bool isAscent)
	{
		ParaglidingIsAscent = isAscent;
		if (Paragliding.GetAnimInstance() is ABP_ParaglidingBase_C aBP_ParaglidingBase_C)
		{
			aBP_ParaglidingBase_C.SetDash(isAscent);
		}
	}

	private void OnUnifiedMoveStateChanged(ECharMoveState oldMoveState, ECharMoveState newMoveState)
	{
		if (oldMoveState == ECharMoveState.Soar || newMoveState == ECharMoveState.Soar)
		{
			RefreshSoarWing();
		}
		if (ActorComp.IsMoveAutonomousProxy && !IsRole && AiWeaponConfigId != 0 && newMoveState == ECharMoveState.KnockUp && oldMoveState != newMoveState)
		{
			ReceiveCharacterKnockUpDropWeapon();
		}
	}

	private void OnChangeMeshAnim()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		if (SoarWing == null || (UnrealScriptStructProxy)(object)SoarWingConfig == (UnrealScriptStructProxy)null)
		{
			return;
		}
		SoarWing.SetAnimClass(default(UClassStackOnlyPtr));
		ResourceSystem.Instance.LoadAsync<UClass>(((FSoftObjectPtr)SoarWingConfig.动画蓝图).ToAssetPathName(), (Action<UClass, string>)((UClass? newClass, string _) =>
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			SoarWing.SetAnimClass(newClass.ClassStackOnlyPtr);
			if (SoarWing.GetAnimInstance() == null)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("Mesh", SoarWing);
				buffer[1] = ("NewClass", newClass);
				instance.Error((ELogModule)86, (ELogAuthor)6, "SetNewSoarWing Error!", (ReadOnlySpan<(string, object)>)buffer);
			}
		}), 100, "js_undefined");
	}

	private void OnHuluHandEffectShowChanged(int tagId, bool tagExist)
	{
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		if (!tagExist)
		{
			if (EffectSystem.Instance.IsValid(HuluHideEffect))
			{
				EffectSystem.Instance.StopEffectById(HuluHideEffect, "[CharacterWeaponComponent.OnHuluHandEffectShowChanged]", immediately: true);
				HuluHideEffect = 0;
			}
			if (!TagComp.HasTag(GameplayTagDefine.EGameplayTagId["角色.BaseRole.状态通用标识.葫芦.葫芦隐藏"]))
			{
				SetHuluHidden(bHidden: false);
			}
		}
		else
		{
			if (EffectSystem.Instance.IsValid(HuluHideEffect))
			{
				return;
			}
			SModelConfig modelConfig = ModelUtil.GetModelConfig(HuluId);
			SetHuluPosition(EHuluPositionState.Hand);
			HuluHideEffect = EffectSystem.Instance.SpawnEffect((UObject?)(object)ActorComp.Actor, new Nullable(((USceneComponent)((ACharacter)ActorComp.Actor).Mesh).D_GetSocketTransform(CharacterNameDefines.Instance.HULU_EFFECT_SOCKET_NAME, (ERelativeTransformSpace)1)), ((object)modelConfig.DA.AssetPathName/*cast due to constrained. prefix*/).ToString(), "[CharacterWeaponComponent.OnHuluHandEffectShowChanged]", new EffectContext(((ObjectBase)((EntityComponent)this).Entity).Id));
			if (EffectSystem.Instance.IsValid(HuluHideEffect))
			{
				OneOf<KuroEffectActorHandle, AActor> effectActor = EffectSystem.Instance.GetEffectActor(HuluHideEffect);
				if (effectActor.IsValid())
				{
					effectActor.K2_AttachToComponent((USceneComponent?)(object)((ACharacter)ActorComp.Actor).Mesh, CharacterNameDefines.Instance.HULU_EFFECT_SOCKET_NAME, (EAttachmentRule)2, (EAttachmentRule)2, (EAttachmentRule)2, bWeldSimulatedBodies: false);
				}
			}
		}
	}

	private void OnHuluGlidingShowChanged(int tagId, bool tagExist)
	{
		if (tagExist)
		{
			SetHuluPosition(EHuluPositionState.Gliding);
			SetHuluHidden(HideHuluWhenGliding, withEffect: false);
		}
		else
		{
			SetHuluPosition(EHuluPositionState.Hand);
			SetHuluHidden(bHidden: false);
		}
	}

	private void OnHuluShowChanged(int tagId, bool tagExist)
	{
		switch (HuluPositionState)
		{
		case EHuluPositionState.Hand:
			SetHuluHidden(tagExist, withEffect: true, checkOriginState: true);
			break;
		case EHuluPositionState.Gliding:
			SetHuluHidden(tagExist, withEffect: false);
			break;
		}
	}

	private void OnTagExistHideWeapon(int tagId, bool tagExist)
	{
		if (tagExist)
		{
			GotHideTags.Add(tagId);
		}
		else
		{
			GotHideTags.Remove(tagId);
		}
	}

	private void CharacterDeadDropWeapon()
	{
		ReceiveRoleDeadDropWeapon();
	}

	protected override bool OnInitData(IEntityArgs? args = null)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		HangTransform = new FTransformDouble();
		WeaponEquipInfo = new WeaponEquipInfo();
		return true;
	}

	protected override bool OnInit()
	{
		return true;
	}

	protected override void OnActivate()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		TimerSystem.Instance.Next((TTimerAction)((float delta) =>
		{
			BaseTagComponent? tagComp = TagComp;
			if (tagComp != null && tagComp.HasTag(skinTag))
			{
				TagComp?.RemoveTag(skinTag);
				TagComp?.AddTag(skinTag);
			}
		}), (Stat)null, (string)null);
		ConcomitantWeaponHelper.SyncWeaponToConcomitants(((EntityComponent)this).Entity);
	}

	protected override bool OnStart()
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Invalid comparison between Unknown and I4
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Invalid comparison between Unknown and I4
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		ActorComp = ((EntityComponent)this).Entity.CheckGetComponent<CharacterActorComponent>();
		AnimComp = ((EntityComponent)this).Entity.GetComponent<CharacterAnimationComponent>();
		TagComp = ((EntityComponent)this).Entity.GetComponent<BaseTagComponent>();
		AudioComp = ((EntityComponent)this).Entity.GetComponent<CharacterAudioComponent>();
		UnifiedStateComp = ((EntityComponent)this).Entity.GetComponent<CharacterUnifiedStateComponent>();
		IsRole = (int)ActorComp.CreatureData.GetEntityType() == 0;
		int isRoleOrRoleMonster;
		if (!IsRole)
		{
			BaseInfoComponent? baseInfo = ActorComp.CreatureData.GetBaseInfo();
			if (baseInfo == null || (int)baseInfo.Category.MonsterMatchType.GetValueOrDefault() != 4)
			{
				isRoleOrRoleMonster = ((ConcomitantWeaponHelper.GetConcomitantWeaponSubMeshNames(((EntityComponent)this).Entity) != null) ? 1 : 0);
				goto IL_00b6;
			}
		}
		isRoleOrRoleMonster = 1;
		goto IL_00b6;
		IL_00b6:
		IsRoleOrRoleMonster = (byte)isRoleOrRoleMonster != 0;
		CacheIndex = 0;
		AiItemMarkId = 0;
		if (ActorComp == null)
		{
			return false;
		}
		InitHuluHideData();
		CreateWeaponMesh();
		LoadHulu();
		int paraglidingSkinId = ActorComp.CreatureData.GetParaglidingSkinId();
		FlySkinConfig value;
		if (paraglidingSkinId > 0)
		{
			Nullable flySkinConfig = SkinConfig.Instance.GetFlySkinConfig(paraglidingSkinId);
			value = flySkinConfig.Value;
			LoadParagliding(value.ModelId);
		}
		else
		{
			int defaultFlySkinModelId = SkinConfig.Instance.GetDefaultFlySkinModelId(EFlySkinType.Paragliding);
			LoadParagliding(defaultFlySkinModelId);
		}
		int soarWingSkinId = ActorComp.CreatureData.GetSoarWingSkinId();
		if (soarWingSkinId > 0)
		{
			Nullable flySkinConfig2 = SkinConfig.Instance.GetFlySkinConfig(soarWingSkinId);
			value = flySkinConfig2.Value;
			LoadSoarWing(value.ModelId);
		}
		else
		{
			int defaultFlySkinModelId2 = SkinConfig.Instance.GetDefaultFlySkinModelId(EFlySkinType.SoarWing);
			LoadSoarWing(defaultFlySkinModelId2);
		}
		if (!IsRole)
		{
			return true;
		}
		EventSystem.Instance.AddWithTarget<Entity, bool>(((EntityComponent)this).Entity, EEventName.RoleOnStateInherit, OnStateInherit);
		EventSystem.Instance.AddWithTarget(((EntityComponent)this).Entity, EEventName.SoarTypeChange, RefreshSoarWing);
		EventSystem.Instance.AddWithTarget<ETimeScaleSourceType, float, int>(((EntityComponent)this).Entity, EEventName.OnForeverTimeDilationAdd, OnSelfCenteredChanged);
		EventSystem.Instance.AddWithTarget<ETimeScaleSourceType, float, int>(((EntityComponent)this).Entity, EEventName.OnForeverTimeDilationRemove, OnSelfCenteredChanged);
		ParaglidingTag = GameplayTagDefine.EGameplayTagId["角色.BaseRole.状态通用标识.滑翔伞切换到手"];
		OnParaglidingChangedTask = TagComp.ListenForTagAddOrRemove(ParaglidingTag, OnParaglidingChanged);
		OnGlidingChangedTask = TagComp.ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["行为状态.动作状态.滑翔"], OnGlidingChanged);
		OnGlidingHoverChangedTask = TagComp.ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["战斗状态.行为改变.滑翔无重力"], OnGlidingHoverChanged);
		OnHuluEffectShowChangedTask = TagComp.ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["角色.BaseRole.状态通用标识.葫芦.葫芦切换到手"], OnHuluHandEffectShowChanged);
		OnHuluGlidingShowChangedTask = TagComp.ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["角色.BaseRole.状态通用标识.葫芦.葫芦切换到滑翔伞"], OnHuluGlidingShowChanged);
		OnHuluShowChangedTask = TagComp.ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["角色.BaseRole.状态通用标识.葫芦.葫芦隐藏"], OnHuluShowChanged);
		CheckOriginState();
		InitWeaponVisibleData();
		InitWeaponHideData();
		CharacterWeapon[] characterWeapons = WeaponMesh.CharacterWeapons;
		foreach (CharacterWeapon weapon in characterWeapons)
		{
			HideWeaponInternal(weapon, hide: true, withEffect: false, bNormaState: true, EWeaponExtraVisibleType.LowCustom, "OnStart-InitHide");
		}
		EventSystem.Instance.AddWithTarget<ECharMoveState, ECharMoveState>(((EntityComponent)this).Entity, EEventName.CharOnUnifiedMoveStateChanged, OnUnifiedMoveStateChanged);
		EventSystem.Instance.AddWithTarget(((EntityComponent)this).Entity, EEventName.CharChangeMeshAnim, OnChangeMeshAnim);
		return true;
	}

	public void OnEntitySoarWingOrParaglidingSkinChangeNotify(EntityFlySkin data)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		foreach (FlySkinInfo skinInfo in data.SkinInfos)
		{
			int num = 0;
			if (skinInfo.SkinId > 0)
			{
				FlySkinConfig value = SkinConfig.Instance.GetFlySkinConfig(skinInfo.SkinId).Value;
				num = value.ModelId;
			}
			else
			{
				num = SkinConfig.Instance.GetDefaultFlySkinModelId((EFlySkinType)skinInfo.SkinType);
			}
			CreatureDataComponent component = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
			if (skinInfo.SkinType == 1)
			{
				component?.SetParaglidingSkinId(skinInfo.SkinId);
				LoadParagliding(num);
			}
			else if (skinInfo.SkinType == 0)
			{
				component?.SetSoarWingSkinId(skinInfo.SkinId);
				LoadSoarWing(num);
			}
		}
	}

	protected override bool OnEnd()
	{
		if (!IsRole)
		{
			return true;
		}
		if (EventSystem.Instance.HasWithTarget<Entity, bool>(((EntityComponent)this).Entity, EEventName.RoleOnStateInherit, OnStateInherit))
		{
			EventSystem.Instance.RemoveWithTarget<Entity, bool>(((EntityComponent)this).Entity, EEventName.RoleOnStateInherit, OnStateInherit);
		}
		EventSystem.Instance.RemoveWithTarget(((EntityComponent)this).Entity, EEventName.SoarTypeChange, RefreshSoarWing);
		EventSystem.Instance.RemoveWithTarget<ETimeScaleSourceType, float, int>(((EntityComponent)this).Entity, EEventName.OnForeverTimeDilationAdd, OnSelfCenteredChanged);
		EventSystem.Instance.RemoveWithTarget<ETimeScaleSourceType, float, int>(((EntityComponent)this).Entity, EEventName.OnForeverTimeDilationRemove, OnSelfCenteredChanged);
		EventSystem.Instance.RemoveWithTarget<ECharMoveState, ECharMoveState>(((EntityComponent)this).Entity, EEventName.CharOnUnifiedMoveStateChanged, OnUnifiedMoveStateChanged);
		EventSystem.Instance.RemoveWithTarget(((EntityComponent)this).Entity, EEventName.CharChangeMeshAnim, OnChangeMeshAnim);
		return true;
	}

	protected override void OnTick(float delta)
	{
		if (IsRoleOrRoleMonster)
		{
			CheckAndHangWeapons(withEffect: true);
		}
		foreach (HideWeaponOrder hideWeaponOrder in HideWeaponOrders)
		{
			if (hideWeaponOrder.Index < 0)
			{
				CharacterWeapon[] characterWeapons = WeaponMesh.CharacterWeapons;
				foreach (CharacterWeapon characterWeapon in characterWeapons)
				{
					if (!hideWeaponOrder.NormaState)
					{
						characterWeapon.VisibleHelper.EnableHiddenInGameByExtraVisibleType(hideWeaponOrder.ExtraType, newEnable: true);
					}
					HideWeaponInternal(characterWeapon, hideWeaponOrder.Hide, hideWeaponOrder.WithEffect, hideWeaponOrder.NormaState, hideWeaponOrder.ExtraType, "OnTick-AllWeapons");
				}
			}
			else if (hideWeaponOrder.Index < WeaponMesh.CharacterWeapons.Length)
			{
				CharacterWeapon characterWeapon2 = WeaponMesh.CharacterWeapons[hideWeaponOrder.Index];
				if (!hideWeaponOrder.NormaState)
				{
					characterWeapon2.VisibleHelper.EnableHiddenInGameByExtraVisibleType(hideWeaponOrder.ExtraType, newEnable: true);
				}
				HideWeaponInternal(characterWeapon2, hideWeaponOrder.Hide, hideWeaponOrder.WithEffect, hideWeaponOrder.NormaState, hideWeaponOrder.ExtraType, $"OnTick-Weapon[{hideWeaponOrder.Index}]");
			}
			else
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("index", hideWeaponOrder.Index);
				buffer[1] = ("BP", ((UnrealUObject)ActorComp.Actor).GetName());
				instance.Warn((ELogModule)29, (ELogAuthor)6, "隐藏武器选择了错误的武器序号", (ReadOnlySpan<(string, object)>)buffer);
			}
		}
		HideWeaponOrders.Clear();
		if (CurrentHangState == 0 && GotHideTags.Count > 0)
		{
			CharacterWeapon[] characterWeapons = WeaponMesh.CharacterWeapons;
			foreach (CharacterWeapon weapon in characterWeapons)
			{
				HideWeaponInternal(weapon, hide: true, withEffect: true, bNormaState: true, EWeaponExtraVisibleType.LowCustom, "OnTick-HideTags");
			}
		}
		LerpWeapons(delta);
		UpdateWeaponBuffEffectsHiddenInGame();
		UpdateWeaponEffectTag();
	}

	protected override bool OnClear()
	{
		ClearWeaponVisibleData();
		WeaponMesh?.Destroy();
		WeaponMesh = null;
		if (EffectSystem.Instance.IsValid(HuluHideEffect))
		{
			EffectSystem.Instance.StopEffectById(HuluHideEffect, "[CharacterWeaponComponent.OnClear]", immediately: true);
			HuluHideEffect = 0;
		}
		if (WeaponInEffectDelay != null)
		{
			TimerSystem.Instance.Remove(WeaponInEffectDelay);
			WeaponInEffectDelay = null;
		}
		if (HideWeaponAfterWeaponInDelay != null)
		{
			TimerSystem.Instance.Remove(HideWeaponAfterWeaponInDelay);
			HideWeaponAfterWeaponInDelay = null;
		}
		if (RefreshSoarWingHandle != null)
		{
			TimerSystem.Instance.Remove(RefreshSoarWingHandle);
			RefreshSoarWingHandle = null;
		}
		if (IsRole)
		{
			OnParaglidingChangedTask.EndTask();
			OnGlidingChangedTask.EndTask();
			OnGlidingHoverChangedTask.EndTask();
			OnParaglidingChangedTask = null;
			OnGlidingChangedTask = null;
			OnGlidingHoverChangedTask = null;
			OnHuluEffectShowChangedTask.EndTask();
			OnHuluEffectShowChangedTask = null;
			OnHuluShowChangedTask.EndTask();
			OnHuluShowChangedTask = null;
			OnHuluGlidingShowChangedTask.EndTask();
			OnHuluGlidingShowChangedTask = null;
			for (int i = 0; i < OnTagExistWeaponHideTasks.Length; i++)
			{
				OnTagExistWeaponHideTasks[i].EndTask();
			}
			OnTagExistWeaponHideTasks = Array.Empty<ITagTask>();
		}
		else
		{
			ClearWeaponForAi();
			AiWeaponConfigId = 0;
		}
		USkeletalMeshComponent? paragliding = Paragliding;
		UAnimInstance val = ((paragliding != null) ? paragliding.GetAnimInstance() : null);
		if (val != null && val.DebugDestructText != null)
		{
			val.DebugDestructText = "";
		}
		return true;
	}

	protected override void OnEnable()
	{
		UpdateWeaponBuffEffectsHiddenInGame();
	}

	protected override void OnDisable(string reason)
	{
		UpdateWeaponBuffEffectsHiddenInGame();
	}

	private void CheckOriginState()
	{
		if (TagComp.HasTag(ParaglidingTag))
		{
			OpenParagliding(bOpen: true);
		}
	}

	private void CreateWeaponMesh()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		WeaponMesh = new CharacterWeaponMesh();
		TArray<UActorComponent> val = ((AActor)ActorComp.Actor).K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(UMeshComponent.StaticClass()));
		List<USkeletalMeshComponent> list = new List<USkeletalMeshComponent>();
		for (int i = 0; i < val.Count; i++)
		{
			UActorComponent val2 = val[i];
			if (val2 is USkeletalMeshComponent && ((UnrealUObject)val2).GetName().StartsWith("WeaponCase"))
			{
				list.Add((USkeletalMeshComponent)(object)((val2 is USkeletalMeshComponent) ? val2 : null));
				((USceneComponent)((val2 is USkeletalMeshComponent) ? val2 : null)).bAbsoluteScale = false;
			}
		}
		if (IsRole)
		{
			RoleInfo value = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>().GetRoleConfig().Value;
			float[] array = value.WeaponScale();
			WeaponScaleVector.Set((double)array[0], (double)array[1], (double)array[2]);
			ref FTransformDouble hangTransform = ref HangTransform;
			FVectorDouble val3 = WeaponScaleVector.ToUeVector(false);
			hangTransform.SetScale3D(ref val3);
		}
		else
		{
			WeaponScaleVector.Set(1.0, 1.0, 1.0);
		}
		WeaponMesh.Init(list, ((ACharacter)ActorComp.Actor).Mesh, ActorComp.Actor, bInUsed: false);
		if (WeaponMesh.CharacterWeapons.Length != 0)
		{
			if (IsRole)
			{
				InitNormalAndBattleSocket();
				EquipWeaponForRole();
				CreateWeaponMeshForRole();
				InitWeaponSceneInteract();
			}
			else if (IsRoleOrRoleMonster)
			{
				InitNormalAndBattleSocket();
				CreateWeaponMeshForRole();
				Vector weaponScaleVector = WeaponScaleVector;
				FVector relativeScale3D = ((USceneComponent)WeaponMesh.CharacterWeapons[0].Mesh).RelativeScale3D;
				weaponScaleVector.FromUeVector(ref relativeScale3D);
			}
		}
		if (!IsRoleOrRoleMonster)
		{
			CreateWeaponMeshForOther();
		}
	}

	private void InitNormalAndBattleSocket()
	{
		SModelConfig modelConfig = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>().GetModelConfig();
		TArray<string> normalSockets = modelConfig.NormalSockets;
		TArray<string> battleSockets = modelConfig.BattleSockets;
		if (normalSockets.Count != battleSockets.Count)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Id", ((UnrealUObject)ActorComp.Actor).GetName());
			buffer[1] = ("ModelId", modelConfig.ID);
			instance.Error((ELogModule)29, (ELogAuthor)58, "角色设置武器失败,两种类型槽位数量不统一", (ReadOnlySpan<(string, object)>)buffer);
		}
		if (normalSockets.Count > WeaponMesh.CharacterWeapons.Length || battleSockets.Count > WeaponMesh.CharacterWeapons.Length)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("Id", ((UnrealUObject)ActorComp.Actor).GetName());
			buffer2[1] = ("ModelId", modelConfig.ID);
			instance2.Error((ELogModule)29, (ELogAuthor)58, "角色设置武器失败,角色蓝图武器组件少于武器数量配置", (ReadOnlySpan<(string, object)>)buffer2);
			WeaponMesh.ChangeCharacterWeapons(normalSockets?.Count ?? 0);
		}
		int num = 0;
		for (int i = 0; i < WeaponMesh.CharacterWeapons.Length; i++)
		{
			CharacterWeapon obj = WeaponMesh.CharacterWeapons[i];
			obj.NormalSocket = FNameUtil.GetDynamicFName(normalSockets[num]);
			obj.BattleSocket = FNameUtil.GetDynamicFName(battleSockets[num]);
			num++;
		}
	}

	private void CreateWeaponMeshForRole()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		CurrentHangState = 0;
		CharacterWeapon[] characterWeapons = WeaponMesh.CharacterWeapons;
		foreach (CharacterWeapon characterWeapon in characterWeapons)
		{
			HangSingleWeapon(characterWeapon, characterWeapon.NormalSocket.Value, HangTransform, withLerp: false);
		}
		HideWeaponAfterWeaponInDelay = null;
	}

	private void CreateWeaponMeshForOther()
	{
		InitAiWeapon();
		EntityComponentPb val = ActorComp.CreatureData?.ComponentDataMap.GetValueOrDefault("MonsterAiComponentPb");
		if (val != null)
		{
			int weaponId = val.MonsterAiComponentPb.WeaponId;
			if (weaponId != 0)
			{
				RegisterCharacterDropWeaponEvent(weaponId);
				ChangeWeaponByWeaponByConfigId(weaponId);
			}
			else
			{
				CurrentHangState = -1;
				WeaponIn(withEffect: false, 0f, "CreateWeaponMeshForOther");
			}
		}
	}

	private void LoadParagliding(int modelConfigId)
	{
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Expected Obj, but got Unknown
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		if (IsRole)
		{
			if (Paragliding == null)
			{
				UActorComponent val = ((AActor)ActorComp.Actor).AddComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(USkeletalMeshComponent.StaticClass()), false, ref MathUtils.Instance.DefaultTransform, false, CharacterNameDefines.Instance.PARAGLIDING_MESH_COMP_NAME);
				USkeletalMeshComponent val2 = (USkeletalMeshComponent)(object)((val is USkeletalMeshComponent) ? val : null);
				((USceneComponent)val2).K2_AttachToComponent((USceneComponent)(object)((ACharacter)ActorComp.Actor).Mesh, CharacterNameDefines.Instance.GLIDEING_SOCKETNAME, (EAttachmentRule)0, (EAttachmentRule)0, (EAttachmentRule)0, true, true);
				Paragliding = val2;
				ActorComp.Actor.CharRenderingComponent.AddComponentByCase(ECharacterControllerCaseType.OtherCase0, (UMeshComponent?)(object)Paragliding);
			}
			FHitResult val3 = new FHitResult();
			SetNewParagliding(modelConfigId);
			((USceneComponent)Paragliding).D_K2_SetRelativeLocation(Vector.ZeroVectorProxy.ToUeVector(false), false, ref val3, false);
			((USceneComponent)Paragliding).K2_SetRelativeRotation(glideRelativeRotator, false, ref val3, false);
			((USceneComponent)Paragliding).D_SetWorldScale3D(Vector.OneVectorProxy.ToUeVector(false));
			HiddenParagliding(bHidden: true);
		}
	}

	private void LoadSoarWing(int modelConfigId)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Expected Obj, but got Unknown
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		if (!IsRole)
		{
			return;
		}
		RoleInfo value = ActorComp.CreatureData.GetRoleConfig().Value;
		Nullable config = ConfigSoarById.GetConfig(value.RoleBody, true);
		if (!config.HasValue)
		{
			return;
		}
		if (SoarWing == null)
		{
			UActorComponent val = ((AActor)ActorComp.Actor).AddComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(USkeletalMeshComponent.StaticClass()), false, ref MathUtils.Instance.DefaultTransform, false, CharacterNameDefines.Instance.SOAR_WING_MESH_COMP_NAME);
			USkeletalMeshComponent val2 = (USkeletalMeshComponent)(object)((val is USkeletalMeshComponent) ? val : null);
			USkeletalMeshComponent mesh = ((ACharacter)ActorComp.Actor).Mesh;
			Soar value2 = config.Value;
			((USceneComponent)val2).K2_AttachToComponent((USceneComponent)(object)mesh, new FName(value2.HangSocket), (EAttachmentRule)0, (EAttachmentRule)0, (EAttachmentRule)0, true, true);
			SoarWing = val2;
			ActorComp.Actor.CharRenderingComponent.AddComponentByCase(ECharacterControllerCaseType.GenericCase0, (UMeshComponent?)(object)val2);
		}
		FHitResult val3 = new FHitResult();
		((USceneComponent)SoarWing).K2_SetRelativeTransform(ref MathUtils.Instance.DefaultTransform, false, ref val3, false);
		RefreshSoarWing();
		SoarWingConfig = ModelUtil.GetModelConfig(modelConfigId);
		ResourceSystem.Instance.LoadAsync<USkeletalMesh>(((FSoftObjectPtr)SoarWingConfig.网格体).ToAssetPathName(), (Action<USkeletalMesh, string>)((USkeletalMesh? baseMesh, string _) =>
		{
			((USkinnedMeshComponent)SoarWing).SetSkeletalMesh(baseMesh, false);
			ResourceSystem.Instance.LoadAsync<UClass>(((FSoftObjectPtr)SoarWingConfig.动画蓝图).ToAssetPathName(), (Action<UClass, string>)((UClass? newClass, string text) =>
			{
				//IL_000c: Unknown result type (might be due to invalid IL or missing references)
				SoarWing.SetAnimClass(newClass.ClassStackOnlyPtr);
				if (SoarWing.GetAnimInstance() == null)
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("Mesh", baseMesh);
					buffer[1] = ("NewClass", newClass);
					instance.Error((ELogModule)86, (ELogAuthor)6, "SetNewSoarWing Error!", (ReadOnlySpan<(string, object)>)buffer);
				}
			}), 100, "js_undefined");
		}), 100, "js_undefined");
	}

	private void HiddenParagliding(bool bHidden)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Expected Obj, but got Unknown
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		FTransform socketTransform = ((USceneComponent)Paragliding).GetSocketTransform(CharacterNameDefines.Instance.ROOT, (ERelativeTransformSpace)0);
		if (socketTransform.GetScale3D().Z > 3f)
		{
			CharacterActorComponent? actorComp = ActorComp;
			Nullable val;
			if (actorComp == null)
			{
				val = null;
			}
			else
			{
				USkeletalMeshComponent mesh = ((ACharacter)actorComp.Actor).Mesh;
				val = ((mesh != null) ? new Nullable(((USceneComponent)mesh).GetSocketTransform(CharacterNameDefines.Instance.GLIDEING_SOCKETNAME, (ERelativeTransformSpace)0)) : ((Nullable)null));
			}
			Nullable val2 = val;
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			ref(string, object) reference = ref buffer[0];
			CharacterActorComponent? actorComp2 = ActorComp;
			object item;
			if (actorComp2 == null)
			{
				item = null;
			}
			else
			{
				TsBaseCharacter actor = actorComp2.Actor;
				item = ((actor != null) ? ((UnrealUObject)actor).GetName() : null);
			}
			reference = ("Actor", item);
			ref(string, object) reference2 = ref buffer[1];
			Nullable val3;
			if (!val2.HasValue)
			{
				val3 = null;
			}
			else
			{
				FTransform valueOrDefault = val2.GetValueOrDefault();
				val3 = valueOrDefault.GetScale3D();
			}
			reference2 = ("BindSocket", val3);
			buffer[2] = ("ParaglidingMesh", ((USceneComponent)Paragliding).K2_GetComponentScale());
			buffer[3] = ("ParaglidingRoot", socketTransform.GetScale3D());
			instance.Warn((ELogModule)86, (ELogAuthor)6, "1136590 Paragliding scale error.", (ReadOnlySpan<(string, object)>)buffer);
		}
		ParaglidingIsOpen = !bHidden;
		TimerSystem.Instance.Next((TTimerAction)((float delta) =>
		{
			((USceneComponent)Paragliding).SetHiddenInGame(!ParaglidingIsOpen, false);
		}), (Stat)null, (string)null);
	}

	public void OpenParagliding(bool bOpen)
	{
		ParaglidingIsOpen = bOpen;
		GameSettingsDeviceRender.Instance.ApplyKuroFITranslucentEnhance(bOpen);
		if (Paragliding == null || !(Paragliding.GetAnimInstance() is ABP_ParaglidingBase_C aBP_ParaglidingBase_C))
		{
			return;
		}
		if (bOpen)
		{
			UAkComponent val = AudioComp?.GetAkComponent();
			if (val != null)
			{
				AudioSystem.Instance.PostEvent("play_role_com_paragliding_open", val, (Nullable)null);
			}
		}
		aBP_ParaglidingBase_C.SetOpenParagliding(bOpen);
		((UAnimInstance)aBP_ParaglidingBase_C).SyncAnimStates((UAnimInstance)null);
		HiddenParagliding(!bOpen);
		if (!bOpen)
		{
			UKuroAnimLibrary.EndAnimNotifyStates((UAnimInstance)(object)aBP_ParaglidingBase_C);
		}
	}

	public void SetNewParagliding(int configId)
	{
		SModelConfig baseConfig = ModelUtil.GetModelConfig(configId);
		ResourceSystem.Instance.LoadAsync<USkeletalMesh>(((FSoftObjectPtr)baseConfig.网格体).ToAssetPathName(), (Action<USkeletalMesh, string>)((USkeletalMesh? baseMesh, string _) =>
		{
			((USkinnedMeshComponent)Paragliding).SetSkeletalMesh(baseMesh, false);
			ResourceSystem.Instance.LoadAsync<UClass>(((FSoftObjectPtr)baseConfig.动画蓝图).ToAssetPathName(), (Action<UClass, string>)((UClass? newClass, string text3) =>
			{
				//IL_0011: Unknown result type (might be due to invalid IL or missing references)
				Paragliding.SetAnimClass(newClass.ClassStackOnlyPtr);
				if (ParaglidingIsOpen)
				{
					OpenParagliding(bOpen: true);
				}
				UAnimInstance animInstance = Paragliding.GetAnimInstance();
				if (animInstance == null)
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("Mesh", baseMesh);
					buffer[1] = ("NewClass", newClass);
					instance.Error((ELogModule)86, (ELogAuthor)6, "SetNewParagliding Error!", (ReadOnlySpan<(string, object)>)buffer);
				}
				else
				{
					string text = (animInstance.DebugDestructText = $"Owner: {ActorComp?.Owner}, Self: {Paragliding} entityId: {((ObjectBase)((EntityComponent)this).Entity).Id} pbDataId: {ActorComp?.CreatureData.GetPbDataId()}");
					Log.Instance.Warn((ELogModule)86, (ELogAuthor)6, text, default(ReadOnlySpan<(string, object)>));
				}
			}), 100, "js_undefined");
		}), 100, "js_undefined");
	}

	public void SyncParagliding(CharacterWeaponComponent weapon, bool syncAnim = true)
	{
		HiddenParagliding(!weapon.ParaglidingIsOpen);
		weapon.HiddenParagliding(bHidden: true);
		ABP_ParaglidingBase_C aBP_ParaglidingBase_C = weapon.Paragliding.GetAnimInstance() as ABP_ParaglidingBase_C;
		if (syncAnim)
		{
			(Paragliding.GetAnimInstance() as ABP_ParaglidingBase_C)?.SyncAnim(aBP_ParaglidingBase_C);
		}
		aBP_ParaglidingBase_C?.SyncAnim(null);
		UKuroAnimLibrary.EndAnimNotifyStates((UAnimInstance)(object)aBP_ParaglidingBase_C);
	}

	private void LoadHulu()
	{
		if (IsRole)
		{
			HuluHideEffect = 0;
			HuluShowMaterialData = null;
			SetNewHulu(GetHuluModelId());
		}
	}

	private void SetNewHulu(int meshId)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		if (HuluId == meshId)
		{
			return;
		}
		HideHuluWhenGliding = false;
		if (Hulu == null)
		{
			UActorComponent val = ((AActor)ActorComp.Actor).AddComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(USkeletalMeshComponent.StaticClass()), false, ref MathUtils.Instance.DefaultTransform, false, CharacterNameDefines.Instance.HULU_MESH_COMP_NAME);
			USkeletalMeshComponent val2 = (USkeletalMeshComponent)(object)((val is USkeletalMeshComponent) ? val : null);
			((USceneComponent)val2).K2_AttachToComponent((USceneComponent)(object)((ACharacter)ActorComp.Actor).Mesh, CharacterNameDefines.Instance.HULU_SOCKET_NAME, (EAttachmentRule)0, (EAttachmentRule)0, (EAttachmentRule)0, true, true);
			val2.SetAnimationMode((EAnimationMode)2);
			Hulu = val2;
			SetHuluPosition(EHuluPositionState.Hand);
		}
		else
		{
			ActorComp.Actor.CharRenderingComponent.RemoveComponentByCase(ECharacterControllerCaseType.HuluCase);
		}
		SModelConfig modelConfig = ModelUtil.GetModelConfig(meshId);
		if ((UnrealScriptStructProxy)(object)modelConfig == (UnrealScriptStructProxy)null)
		{
			CreatureDataComponent component = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Id", meshId);
			buffer[1] = ("roleId", component?.GetRoleId());
			instance.Error((ELogModule)29, (ELogAuthor)58, "该葫芦Id没有配置Config", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		HuluId = meshId;
		Nullable config = ConfigCalabashMeshByMeshId.GetConfig(HuluId, true);
		object obj;
		CalabashMesh val3;
		if (!config.HasValue)
		{
			obj = null;
		}
		else
		{
			val3 = config.GetValueOrDefault();
			obj = val3.OldEffects();
		}
		if (obj == null)
		{
			obj = Array.Empty<string>();
		}
		string[] array = (string[])obj;
		object obj2;
		if (!config.HasValue)
		{
			obj2 = null;
		}
		else
		{
			val3 = config.GetValueOrDefault();
			obj2 = val3.NewEffects();
		}
		if (obj2 == null)
		{
			obj2 = Array.Empty<string>();
		}
		string[] array2 = (string[])obj2;
		for (int i = 0; i < array.Length; i++)
		{
			string key = array[i];
			string value = array2[i];
			ActorComp.ReplaceEffectMap[key] = value;
		}
		int hideHuluWhenGliding;
		if (!config.HasValue)
		{
			hideHuluWhenGliding = 0;
		}
		else
		{
			val3 = config.Value;
			hideHuluWhenGliding = ((val3.HideParaglider > 0) ? 1 : 0);
		}
		HideHuluWhenGliding = (byte)hideHuluWhenGliding != 0;
		ResourceSystem.Instance.LoadAsync<USkeletalMesh>(((FSoftObjectPtr)modelConfig.网格体).ToAssetPathName(), (Action<USkeletalMesh, string>)((USkeletalMesh? mesh, string _) =>
		{
			if (mesh == null)
			{
				Log.Instance.Error((ELogModule)29, (ELogAuthor)58, "该葫芦Id没有配置网格体", new ReadOnlySpan<(string, object)>(("Id", (object)meshId)));
			}
			else
			{
				((USkinnedMeshComponent)Hulu).SetSkeletalMesh(mesh, true);
				ActorComp.Actor.CharRenderingComponent.AddComponentByCase(ECharacterControllerCaseType.HuluCase, (UMeshComponent?)(object)Hulu);
				SetHuluHidden(bHidden: false, withEffect: true, checkOriginState: true);
			}
		}), 100, "js_undefined");
	}

	private void SetHuluPosition(EHuluPositionState newPosition)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		if (newPosition != HuluPositionState)
		{
			USkeletalMeshComponent val = null;
			FName val2 = FNameUtil.EMPTY;
			switch (newPosition)
			{
			case EHuluPositionState.Hand:
				val2 = CharacterNameDefines.Instance.HULU_SOCKET_NAME;
				val = ((ACharacter)ActorComp.Actor).Mesh;
				break;
			case EHuluPositionState.Gliding:
				val2 = CharacterNameDefines.Instance.HULU_GLIDEING_SOCKET_NAME;
				val = Paragliding;
				break;
			}
			((USceneComponent)Hulu).K2_AttachToComponent((USceneComponent)(object)val, val2, (EAttachmentRule)0, (EAttachmentRule)0, (EAttachmentRule)0, true, true);
			HuluPositionState = newPosition;
		}
	}

	public int GetHuluId()
	{
		return HuluId;
	}

	public void SetHuluHidden(bool bHidden, bool withEffect = true, bool checkOriginState = false)
	{
		bool flag = bHidden;
		bool flag2 = withEffect;
		if (HideHuluConfig && HuluPositionState == EHuluPositionState.Hand)
		{
			flag = true;
			flag2 = false;
		}
		if (checkOriginState && ((USceneComponent)Hulu).bHiddenInGame == flag)
		{
			return;
		}
		if (!flag2)
		{
			if (HuluShowMaterialData.HasValue && HuluShowMaterialData >= 0)
			{
				ActorComp.Actor.CharRenderingComponent.RemoveMaterialControllerData(HuluShowMaterialData.Value);
				HuluShowMaterialData = null;
			}
			((USceneComponent)Hulu).SetHiddenInGame(flag, false);
		}
		else if (!flag)
		{
			if (HuluShowMaterialData.HasValue && HuluShowMaterialData >= 0)
			{
				ActorComp.Actor.CharRenderingComponent.RemoveMaterialControllerData(HuluShowMaterialData.Value);
				HuluShowMaterialData = null;
			}
			((USceneComponent)Hulu).SetHiddenInGame(true, false);
			ResourceSystem.Instance.LoadAsync<PD_CharacterControllerData_C>("/Game/Aki/Effect/MaterialController/Common/DA_Fx_HuluStart.DA_Fx_HuluStart", (Action<PD_CharacterControllerData_C, string>)((PD_CharacterControllerData_C? materialControllerData, string _) =>
			{
				if (HuluPositionState != EHuluPositionState.Gliding)
				{
					HuluShowMaterialData = ActorComp.Actor.CharRenderingComponent.AddMaterialControllerData((UObject?)(object)materialControllerData);
					((USceneComponent)Hulu).SetHiddenInGame(false, false);
				}
			}), 100, "js_undefined");
		}
		else
		{
			if (HuluShowMaterialData.HasValue && HuluShowMaterialData >= 0)
			{
				ActorComp.Actor.CharRenderingComponent.RemoveMaterialControllerData(HuluShowMaterialData.Value);
				HuluShowMaterialData = null;
			}
			((USceneComponent)Hulu).SetHiddenInGame(bHidden, false);
		}
	}

	public void OnEntityHuluSkinChangeNotify(int skinId)
	{
		SetNewHulu(GetHuluModelId(skinId));
	}

	private int GetHuluModelId(int skinId = 0)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		int num2 = ((skinId != 0) ? skinId : (((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>()?.HuluSkinId ?? 0));
		if (num2 > 0)
		{
			CalabashSkin calabashSkinConfig = SkinConfig.Instance.GetCalabashSkinConfig(num2);
			return calabashSkinConfig.ModelId;
		}
		CreatureDataComponent component = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
		RoleInfo value = RoleConfig.Instance.GetRoleConfig(component.GetRoleId()).Value;
		return CharacterUtils.GetHuluModelId(value.PartyId);
	}

	private void InitAiWeapon()
	{
		AiWeaponConfigId = 0;
	}

	public void ClearWeaponForAi()
	{
		CurrentHangState = 0;
		WeaponMesh?.ChangeCharacterWeapons(0);
		AiItemMarkId = 0;
		UnRegisterCharacterDropWeaponEvent();
	}

	public void ChangeWeaponByWeaponByConfigId(int config)
	{
		SWeaponSocketItem weaponConfigByConfigId = AiWeaponModel.Instance.GetWeaponConfigByConfigId(config, ((EntityComponent)this).Entity);
		if ((UnrealScriptStructProxy)(object)weaponConfigByConfigId != (UnrealScriptStructProxy)null)
		{
			ChangeWeaponByWeaponSocketItem(weaponConfigByConfigId);
			return;
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("Id", ((UnrealUObject)ActorComp.Actor).GetName());
		buffer[1] = ("Char", ((UnrealUObject)ActorComp.Actor).GetName());
		buffer[2] = ("Item config id", config);
		instance.Error((ELogModule)29, (ELogAuthor)58, "Ai改变武器失败,原因Config配置错误", (ReadOnlySpan<(string, object)>)buffer);
	}

	public void ChangeWeaponByWeaponSocketItem(SWeaponSocketItem weaponSocket)
	{
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		OldWeaponHidden();
		CurrentHangState = 1;
		TempSocketItem = weaponSocket;
		if (WeaponInEffectDelay != null)
		{
			TimerSystem.Instance.Remove(WeaponInEffectDelay);
			WeaponInEffectDelay = null;
		}
		CharacterWeapon[] array = WeaponMesh.ChangeCharacterWeapons(TempSocketItem.Meshes.Num());
		ActorComp.Actor.CharRenderingComponent.Init(ActorComp.Actor.RenderType);
		int num = 0;
		CharacterWeapon[] array2 = array;
		foreach (CharacterWeapon weapon in array2)
		{
			SWeaponMesh sWeaponMesh = TempSocketItem.Meshes.Get(num);
			UMeshComponent mesh = weapon.Mesh;
			string effectPath = ((object)TempSocketItem.WeaponEffectPath.AssetPathName/*cast due to constrained. prefix*/).ToString();
			string animPath = ((FSoftObjectPtr)sWeaponMesh.AnimInstanceSoftPtr).ToAssetPathName();
			if (mesh is USkeletalMeshComponent)
			{
				ResourceSystem.Instance.LoadAsync<USkeletalMesh>(((FSoftObjectPtr)sWeaponMesh.MeshSoftPtr).ToAssetPathName(), (Action<USkeletalMesh, string>)((USkeletalMesh? skeletalMesh, string _) =>
				{
					UMeshComponent val = mesh;
					((USkinnedMeshComponent)((val is USkeletalMeshComponent) ? val : null)).SetSkeletalMesh(skeletalMesh, true);
					if (animPath != "")
					{
						ResourceSystem.Instance.LoadAsync<UClass>(animPath, (Action<UClass, string>)((UClass? animClass, string text) =>
						{
							//IL_000c: Unknown result type (might be due to invalid IL or missing references)
							UMeshComponent val2 = mesh;
							((USkeletalMeshComponent)((val2 is USkeletalMeshComponent) ? val2 : null)).SetAnimClass(animClass.ClassStackOnlyPtr);
						}), 100, "js_undefined");
					}
					if (!(effectPath == "") && !(effectPath == "None"))
					{
						ResourceSystem.Instance.LoadAsync<PD_CharacterControllerData_C>(effectPath, (Action<PD_CharacterControllerData_C, string>)((PD_CharacterControllerData_C? effect, string text) =>
						{
							weapon.BattleEffectId = ActorComp.Actor.CharRenderingComponent.AddMaterialControllerData((UObject?)(object)effect);
						}), 100, "js_undefined");
					}
				}), 100, "js_undefined");
			}
			weapon.WeaponHidden = false;
			weapon.BattleEffectId = null;
			weapon.BattleSocket = sWeaponMesh.SocketName;
			num++;
		}
		WeaponOutInternal(0f, "ChangeWeaponByWeaponSocketItem");
		TempSocketItem = null;
		TempEntityConfig = null;
		if ((UnrealScriptStructProxy)(object)TempEntityConfig != (UnrealScriptStructProxy)null)
		{
			Log.Instance.Error((ELogModule)29, (ELogAuthor)58, "Ai改变武器失败,Config没有被清理", new ReadOnlySpan<(string, object)>(("Id", (object)TempEntityConfig)));
		}
	}

	public bool EquipWeaponForRole()
	{
		EntityComponentPb? valueOrDefault = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>().ComponentDataMap.GetValueOrDefault("EquipComponent");
		EquipComponentPb val = ((valueOrDefault != null) ? valueOrDefault.EquipComponent : null);
		if (val == null)
		{
			return false;
		}
		return EquipWeaponForRoleByWeaponComponent(val);
	}

	public bool EquipWeaponForRoleByWeaponComponent(EquipComponentPb equipComponent)
	{
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		if (!WeaponEquipInfo.SetData(equipComponent))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			ref(string, object) reference = ref buffer[0];
			CharacterActorComponent? actorComp = ActorComp;
			object item;
			if (actorComp == null)
			{
				item = null;
			}
			else
			{
				TsBaseCharacter actor = actorComp.Actor;
				item = ((actor != null) ? ((UnrealUObject)actor).GetName() : null);
			}
			reference = ("Character", item);
			buffer[1] = ("ConfigId", ActorComp?.CreatureData.GetRoleId());
			buffer[2] = ("weaponId", equipComponent.WeaponId);
			buffer[3] = ("WeaponBreachLevel", equipComponent.WeaponBreachLevel);
			instance.Error((ELogModule)29, (ELogAuthor)6, "[武器组件]获取武器配置失败 pb", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		Nullable weaponConfig = WeaponEquipInfo._WeaponConfig;
		if (!weaponConfig.HasValue)
		{
			return false;
		}
		NoHideWeaponEffect = noHideEffectWeaponIds.Contains(equipComponent.WeaponId);
		WeaponConf value = weaponConfig.Value;
		ShowWeaponAfterHide = value.HiddenTime > 0f;
		value = weaponConfig.Value;
		WeaponSwitchTime = value.HiddenTime;
		(int[], long[]) weaponModels = GetWeaponModels();
		return SetEquipWeaponModels(weaponModels.Item1, weaponModels.Item2);
	}

	private (int[] Models, long[] BuffIds) GetWeaponModels()
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		long[] item = Array.Empty<long>();
		int weaponSkinId = ActorComp.CreatureData.GetWeaponSkinId();
		int[] item2;
		if (weaponSkinId > 0)
		{
			WeaponSkin weaponSkinConfig = SkinConfig.Instance.GetWeaponSkinConfig(weaponSkinId);
			item2 = weaponSkinConfig.Models();
			item = weaponSkinConfig.Effect();
		}
		else
		{
			WeaponConf value = WeaponEquipInfo._WeaponConfig.Value;
			item2 = value.Models();
		}
		return (Models: item2, BuffIds: item);
	}

	private bool SetEquipWeaponModels(int[] modelIds, long[] skinBuffIds = null)
	{
		if (modelIds.Length != WeaponMesh.CharacterWeapons.Length)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Id", TempEntityConfig);
			buffer[1] = ("ModelIds", modelIds);
			instance.Error((ELogModule)29, (ELogAuthor)58, "角色配置武器失败 蓝图武器component数量与配置数量不配置", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		ECharacterControllerCaseType eCharacterControllerCaseType = ECharacterControllerCaseType.WeaponCase0;
		for (int i = 0; i < CacheIndex; i++)
		{
			ActorComp.Actor.CharRenderingComponent.RemoveComponentByCase(eCharacterControllerCaseType);
			eCharacterControllerCaseType++;
		}
		int num = 0;
		NoHideWeaponEffect = false;
		if (LoadSkeletalMeshHandles.Count > 0)
		{
			foreach (int loadSkeletalMeshHandle in LoadSkeletalMeshHandles)
			{
				ResourceSystem.Instance.CancelAsyncLoad(loadSkeletalMeshHandle);
			}
			LoadSkeletalMeshHandles.Clear();
		}
		foreach (int num2 in modelIds)
		{
			NoHideWeaponEffect = (NoHideWeaponEffect ? NoHideWeaponEffect : noHideEffectWeaponIds.Contains(num2));
			UMeshComponent weaponMesh = WeaponMesh.CharacterWeapons[num].Mesh;
			if (!(weaponMesh is USkeletalMeshComponent) || !((UnrealObject)weaponMesh).IsValid())
			{
				continue;
			}
			ECharacterControllerCaseType weaponCase2 = (ECharacterControllerCaseType)(1 + (byte)num);
			SModelConfig modelConfig = ModelUtil.GetModelConfig(num2);
			if ((UnrealScriptStructProxy)(object)modelConfig == (UnrealScriptStructProxy)null)
			{
				continue;
			}
			_003C_003Ec__DisplayClass111_0 CS_0024_003C_003E8__locals2;
			int item = ResourceSystem.Instance.LoadAsync<USkeletalMesh>(((FSoftObjectPtr)modelConfig.网格体).ToAssetPathName(), (Action<USkeletalMesh, string>)((USkeletalMesh? skeletalMesh, string _) =>
			{
				//IL_0056: Unknown result type (might be due to invalid IL or missing references)
				//IL_005c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0126: Unknown result type (might be due to invalid IL or missing references)
				//IL_012b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0185: Unknown result type (might be due to invalid IL or missing references)
				_003C_003Ec__DisplayClass111_1 CS_0024_003C_003E8__locals8 = new _003C_003Ec__DisplayClass111_1();
				CS_0024_003C_003E8__locals8.CS_0024_003C_003E8__locals1 = CS_0024_003C_003E8__locals2;
				if (skeletalMesh != null)
				{
					int numMaterials = ((UPrimitiveComponent)weaponMesh).GetNumMaterials();
					for (int k = 0; k < numMaterials; k++)
					{
						((UPrimitiveComponent)weaponMesh).SetMaterial(k, (UMaterialInterface)null);
					}
					TArray<FSkeletalMaterial> materials = skeletalMesh.Materials;
					int num3 = materials.Num();
					UMeshComponent val = weaponMesh;
					((USkeletalMeshComponent)((val is USkeletalMeshComponent) ? val : null)).SetAnimClass(default(UClassStackOnlyPtr));
					UMeshComponent val2 = weaponMesh;
					((USkinnedMeshComponent)((val2 is USkeletalMeshComponent) ? val2 : null)).SetSkeletalMesh(skeletalMesh, true);
					for (int l = 0; l < num3; l++)
					{
						((UPrimitiveComponent)weaponMesh).SetMaterial(l, materials.Get(l).MaterialInterface);
					}
					string text = ((FSoftObjectPtr)modelConfig.动画蓝图).ToAssetPathName();
					if (text != "")
					{
						ResourceSystem.Instance.LoadAsync<UClass>(text, (Action<UClass, string>)((UClass? animInstanceClass, string text2) =>
						{
							//IL_000f: Unknown result type (might be due to invalid IL or missing references)
							if (animInstanceClass != null)
							{
								UMeshComponent val4 = weaponMesh;
								((USkeletalMeshComponent)((val4 is USkeletalMeshComponent) ? val4 : null)).SetAnimClass(animInstanceClass.ClassStackOnlyPtr);
							}
						}), 100, "js_undefined");
					}
					ActorComp.Actor.CharRenderingComponent.AddComponentByCase(weaponCase2, weaponMesh);
					CS_0024_003C_003E8__locals8.upgradePath = ((object)modelConfig.DA.AssetPathName/*cast due to constrained. prefix*/).ToString();
					if (CS_0024_003C_003E8__locals8.upgradePath != "None" && CS_0024_003C_003E8__locals8.upgradePath != "")
					{
						UMeshComponent val3 = weaponMesh;
						CS_0024_003C_003E8__locals8.cachedInnerMesh = ((USkinnedMeshComponent)((val3 is USkeletalMeshComponent) ? val3 : null)).SkeletalMesh;
						CS_0024_003C_003E8__locals8.weaponController = WeaponController.Instance;
						UniTaskExtensions.Forget(LoadWeaponMatDataAsync());
					}
					EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.CharacterWeaponLoaded, ((UnrealUObject)weaponMesh).GetName());
				}
				[AsyncStateMachine(typeof(_003C_003Ec__DisplayClass111_1._003C_003CSetEquipWeaponModels_003Eg__LoadWeaponMatDataAsync_007C2_003Ed))]
				UniTask LoadWeaponMatDataAsync()
				{
					//IL_0002: Unknown result type (might be due to invalid IL or missing references)
					//IL_0007: Unknown result type (might be due to invalid IL or missing references)
					//IL_0031: Unknown result type (might be due to invalid IL or missing references)
					_003C_003Ec__DisplayClass111_1._003C_003CSetEquipWeaponModels_003Eg__LoadWeaponMatDataAsync_007C2_003Ed obj = default;
					obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
					obj._003C_003E4__this = CS_0024_003C_003E8__locals8;
					obj._003C_003E1__state = -1;
					obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass111_1._003C_003CSetEquipWeaponModels_003Eg__LoadWeaponMatDataAsync_007C2_003Ed>(ref obj);
					return obj._003C_003Et__builder.Task;
				}
			}), 100, "js_undefined");
			LoadSkeletalMeshHandles.Add(item);
			num++;
		}
		CacheIndex = num;
		if (ActorComp.CreatureData.GetWeaponSkinId() > 0)
		{
			TagComp?.AddTag(skinTag);
		}
		else
		{
			TagComp?.RemoveTag(skinTag);
		}
		UpdateSkinBuffs(skinBuffIds ?? Array.Empty<long>());
		return true;
	}

	private void UpdateSkinBuffs(long[] skinBuffIds)
	{
		if (!IsRole)
		{
			return;
		}
		BaseBuffComponent component = ((EntityComponent)this).Entity.GetComponent<BaseBuffComponent>();
		if (component == null)
		{
			return;
		}
		HashSet<long> hashSet = new HashSet<long>(skinBuffIds);
		List<long> list = new List<long>();
		foreach (long appliedSkinBuffId in AppliedSkinBuffIds)
		{
			if (!hashSet.Contains(appliedSkinBuffId))
			{
				component.RemoveBuff(appliedSkinBuffId, -1, "武器皮肤buff移除", -1L);
				list.Add(appliedSkinBuffId);
			}
		}
		foreach (long item in list)
		{
			AppliedSkinBuffIds.Remove(item);
		}
		foreach (long item2 in hashSet)
		{
			if (!AppliedSkinBuffIds.Contains(item2))
			{
				component.AddBuff(item2, new AddBuffParam
				{
					InstigatorId = component.CreatureDataId,
					PreMessageId = -1L,
					Reason = "武器皮肤buff添加"
				});
				AppliedSkinBuffIds.Add(item2);
			}
		}
	}

	public void OnEquipWeaponForRoleNotify(EntityEquipChangeNotify notify)
	{
		EquipWeaponForRoleByWeaponComponent(notify.EquipComponent);
		ConcomitantWeaponHelper.SyncWeaponToConcomitants(((EntityComponent)this).Entity);
	}

	public void OnEntityEquipSkinChangeNotify(EntityEquipSkinChangeNotify notify)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		int weaponSkinId = notify.RoleWeaponSkinComponent.WeaponSkinId;
		ActorComp.CreatureData.SetWeaponSkinId(weaponSkinId);
		if (weaponSkinId == 0)
		{
			WeaponConf value = WeaponEquipInfo._WeaponConfig.Value;
			SetEquipWeaponModels(value.Models());
		}
		else
		{
			WeaponSkin weaponSkinConfig = SkinConfig.Instance.GetWeaponSkinConfig(weaponSkinId);
			int[] modelIds = weaponSkinConfig.Models();
			SetEquipWeaponModels(modelIds, weaponSkinConfig.Effect());
		}
		ConcomitantWeaponHelper.SyncWeaponToConcomitants(((EntityComponent)this).Entity);
	}

	protected void CheckAndHangWeapons(bool withEffect)
	{
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentHangState == 0)
		{
			if (TagComp.HasTag(GameplayTagDefine.EGameplayTagId["角色.BaseRole.状态通用标识.武器切换到手"]))
			{
				WeaponOut(0f, "武器切换到手");
			}
			return;
		}
		CharacterAnimationComponent? animComp = AnimComp;
		if ((animComp == null || !((EntityComponent)animComp).Valid || AnimComp.BattleIdleEndTime <= 0f) && !TagComp.HasTag(GameplayTagDefine.EGameplayTagId["角色.BaseRole.状态通用标识.武器切换到手"]) && (!((EntityComponent)AnimComp).Valid || AnimComp.MainAnimInstance == null || AnimComp.MainAnimInstance.GetMainAnimsCurveValueWithDelta(CharacterNameDefines.Instance.KEEP_WEAPON_OUT_NAME, 0f, false, false) < 0.1f))
		{
			WeaponIn(withEffect, 0f, "CheckAndHangWeapons");
		}
	}

	public void HideWeaponsWhenHideBones(bool hide, FName socketName)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (ActorComp == null)
		{
			return;
		}
		FName rOOT = CharacterNameDefines.Instance.ROOT;
		CharacterWeapon[] characterWeapons = WeaponMesh.CharacterWeapons;
		foreach (CharacterWeapon characterWeapon in characterWeapons)
		{
			FName val = ((USceneComponent)characterWeapon.Mesh).GetAttachSocketName();
			if (!FNameUtil.IsEmpty((Nullable)val))
			{
				while (!rOOT.Equals(val) && !socketName.Equals(val))
				{
					val = ((USkinnedMeshComponent)((ACharacter)ActorComp.Actor).Mesh).GetParentBone(val);
				}
				if (val.Equals(socketName))
				{
					((USceneComponent)characterWeapon.Mesh).SetHiddenInGame(hide, false);
				}
			}
		}
	}

	private void LerpWeapons(float delta)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected Obj, but got Unknown
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		if (!(CurrentLerpTime >= LerpTimeLength) && ActorComp != null)
		{
			CurrentLerpTime += delta;
			float num = Math.Min(CurrentLerpTime / LerpTimeLength, 1f);
			FHitResult val = new FHitResult();
			CharacterWeapon[] characterWeapons = WeaponMesh.CharacterWeapons;
			foreach (CharacterWeapon characterWeapon in characterWeapons)
			{
				FTransformDouble val2 = UKismetMathLibrary.D_TLerp(ref characterWeapon.LerpStartTransform, ref characterWeapon.LerpEndTransform, num, (ELerpInterpolationMode)0);
				FVectorDouble val3 = WeaponScaleVector.ToUeVector(false);
				val2.SetScale3D(ref val3);
				((USceneComponent)characterWeapon.Mesh).D_K2_SetRelativeTransform(ref val2, false, ref val, false);
			}
		}
	}

	protected void WeaponInInternal(bool withEffect, float lerpTime = 0f, string reason = "")
	{
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Expected Obj, but got Unknown
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Expected Obj, but got Unknown
		CurrentHangState = 0;
		if (ActorComp == null)
		{
			return;
		}
		if (WeaponInEffectDelay != null)
		{
			TimerSystem.Instance.Remove(WeaponInEffectDelay);
			WeaponInEffectDelay = null;
		}
		if (HideWeaponAfterWeaponInDelay != null)
		{
			TimerSystem.Instance.Remove(HideWeaponAfterWeaponInDelay);
			HideWeaponAfterWeaponInDelay = null;
		}
		CharacterWeapon[] characterWeapons;
		if (!ShowWeaponAfterHide)
		{
			characterWeapons = WeaponMesh.CharacterWeapons;
			foreach (CharacterWeapon characterWeapon in characterWeapons)
			{
				HangSingleWeapon(characterWeapon, GetSafeSocketName(characterWeapon.NormalSocket), HangTransform, lerpTime > 0f);
				HideWeaponInternal(characterWeapon, hide: true, withEffect: true, bNormaState: true, EWeaponExtraVisibleType.LowCustom, "WeaponInInternal-NoShow");
			}
			return;
		}
		HideWeaponAfterWeaponInDelay = TimerSystem.Instance.Delay((TTimerAction)((float delta) =>
		{
			HideWeapon(-1, hide: true, withEffect: true, bNormaState: false, EWeaponExtraVisibleType.LowCustom, "WeaponInInternal-DelayHide");
			HideWeaponAfterWeaponInDelay = null;
		}), WeaponSwitchTime * 1000f, (Stat)null, (string)null, true, 1f);
		LerpTimeLength = lerpTime;
		CurrentLerpTime = 0f;
		if (lerpTime > 0f || !withEffect)
		{
			characterWeapons = WeaponMesh.CharacterWeapons;
			foreach (CharacterWeapon characterWeapon2 in characterWeapons)
			{
				HangSingleWeapon(characterWeapon2, GetSafeSocketName(characterWeapon2.NormalSocket), HangTransform, lerpTime > 0f);
				HideWeaponInternal(characterWeapon2, hide: false, withEffect: true, bNormaState: true, EWeaponExtraVisibleType.LowCustom, "WeaponInInternal-NoEffect");
			}
			return;
		}
		characterWeapons = WeaponMesh.CharacterWeapons;
		foreach (CharacterWeapon characterWeapon3 in characterWeapons)
		{
			characterWeapon3.BattleEffectId = ActorComp.Actor.CharRenderingComponent.AddMaterialControllerData((UObject?)(object)ActorComp.Actor.WeaponInEffect);
			if (!characterWeapon3.WeaponHidden)
			{
				HideWeaponInternal(characterWeapon3, hide: true, withEffect: true, bNormaState: true, EWeaponExtraVisibleType.LowCustom, "WeaponInInternal-WithEffect");
			}
		}
		WeaponInEffectDelay = TimerSystem.Instance.Delay((TTimerAction)((float delta) =>
		{
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			WeaponInEffectDelay = null;
			CharacterWeapon[] characterWeapons2 = WeaponMesh.CharacterWeapons;
			foreach (CharacterWeapon characterWeapon4 in characterWeapons2)
			{
				HangSingleWeapon(characterWeapon4, GetSafeSocketName(characterWeapon4.NormalSocket), HangTransform, lerpTime > 0f);
				HideWeaponInternal(characterWeapon4, hide: false, withEffect: true, bNormaState: true, EWeaponExtraVisibleType.LowCustom, "WeaponInInternal-DelayedShow");
			}
		}), 100f, (Stat)null, (string)null, true, 1f);
	}

	protected void WeaponIn(bool withEffect, float lerpTime = 0f, string reason = "")
	{
		if (CurrentHangState != 0)
		{
			WeaponInInternal(withEffect, lerpTime, reason);
		}
	}

	private FName GetSafeSocketName(Nullable socketName)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		return socketName ?? FNameUtil.EMPTY;
	}

	protected void OldWeaponHidden()
	{
		if (ActorComp != null)
		{
			if (WeaponInEffectDelay != null)
			{
				TimerSystem.Instance.Remove(WeaponInEffectDelay);
				WeaponInEffectDelay = null;
			}
			CharacterWeapon[] characterWeapons = WeaponMesh.CharacterWeapons;
			foreach (CharacterWeapon weapon in characterWeapons)
			{
				HideWeaponInternal(weapon, hide: true, withEffect: true, bNormaState: true, EWeaponExtraVisibleType.LowCustom, "OldWeaponHidden");
			}
		}
	}

	protected void WeaponOutInternal(float lerpTime = 0f, string reason = "")
	{
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		CurrentHangState = 1;
		if (ActorComp == null)
		{
			return;
		}
		if (WeaponInEffectDelay != null)
		{
			TimerSystem.Instance.Remove(WeaponInEffectDelay);
			WeaponInEffectDelay = null;
		}
		if (HideWeaponAfterWeaponInDelay != null)
		{
			TimerSystem.Instance.Remove(HideWeaponAfterWeaponInDelay);
			HideWeaponAfterWeaponInDelay = null;
		}
		LerpTimeLength = lerpTime;
		if (lerpTime > 0f)
		{
			CurrentLerpTime = 0f;
		}
		CharacterWeapon[] characterWeapons = WeaponMesh.CharacterWeapons;
		foreach (CharacterWeapon characterWeapon in characterWeapons)
		{
			HangSingleWeapon(characterWeapon, characterWeapon.BattleSocket.Value, HangTransform, lerpTime > 0f);
			HideWeaponInternal(characterWeapon, hide: false, withEffect: true, bNormaState: true, EWeaponExtraVisibleType.LowCustom, "WeaponOutInternal");
			if (characterWeapon.BattleEffectId.HasValue && characterWeapon.BattleEffectId > 0)
			{
				ActorComp.Actor.CharRenderingComponent.RemoveMaterialControllerData(characterWeapon.BattleEffectId.Value);
				characterWeapon.BattleEffectId = 0;
			}
		}
	}

	protected void WeaponOut(float lerpTime = 0f, string reason = "")
	{
		if (CurrentHangState != 1)
		{
			WeaponOutInternal(lerpTime, reason);
		}
	}

	private void HangSingleWeapon(CharacterWeapon weapon, FName socketName, FTransformDouble localTrans, bool withLerp)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected Obj, but got Unknown
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		((USceneComponent)((ACharacter)ActorComp.Actor).Mesh).D_GetSocketTransform(socketName, (ERelativeTransformSpace)0);
		FVectorDouble val = WeaponScaleVector.ToUeVector(false);
		localTrans.SetScale3D(ref val);
		if (withLerp)
		{
			weapon.LerpStartTransform = new FTransformDouble();
			ref FTransformDouble lerpStartTransform = ref weapon.LerpStartTransform;
			val = WeaponScaleVector.ToUeVector(false);
			lerpStartTransform.SetScale3D(ref val);
			weapon.LerpEndTransform = localTrans;
		}
		((USceneComponent)weapon.Mesh).K2_AttachToComponent((USceneComponent)(object)((ACharacter)ActorComp.Actor).Mesh, socketName, (EAttachmentRule)0, (EAttachmentRule)0, (EAttachmentRule)0, true, true);
		FHitResult val2 = new FHitResult();
		if (withLerp)
		{
			((USceneComponent)weapon.Mesh).D_K2_SetRelativeTransform(ref weapon.LerpStartTransform, false, ref val2, true);
		}
		else
		{
			((USceneComponent)weapon.Mesh).D_K2_SetRelativeTransform(ref localTrans, false, ref val2, true);
		}
	}

	public bool ChangeWeaponHangState(int weaponState, TArray<FName> sockets, TArray<FTransform> transforms, float lerpTime, string reason)
	{
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentHangState == weaponState)
		{
			return true;
		}
		switch (weaponState)
		{
		case 0:
			WeaponIn(withEffect: false, lerpTime, reason);
			break;
		case 1:
			WeaponOut(lerpTime, reason);
			break;
		default:
		{
			CurrentHangState = weaponState;
			if (WeaponInEffectDelay != null)
			{
				TimerSystem.Instance.Remove(WeaponInEffectDelay);
				WeaponInEffectDelay = null;
			}
			if (HideWeaponAfterWeaponInDelay != null)
			{
				TimerSystem.Instance.Remove(HideWeaponAfterWeaponInDelay);
				HideWeaponAfterWeaponInDelay = null;
			}
			if (sockets.Num() != WeaponMesh.CharacterWeapons.Length || transforms.Num() != WeaponMesh.CharacterWeapons.Length)
			{
				Log.Instance.Error((ELogModule)29, (ELogAuthor)6, "切换武器挂载需要与本身武器部件数量一样的输入数据", new ReadOnlySpan<(string, object)>(("Char", (object)((UnrealUObject)ActorComp.Actor).GetName())));
				return false;
			}
			LerpTimeLength = lerpTime;
			if (lerpTime > 0f)
			{
				CurrentLerpTime = 0f;
			}
			int num = 0;
			CharacterWeapon[] characterWeapons = WeaponMesh.CharacterWeapons;
			foreach (CharacterWeapon characterWeapon in characterWeapons)
			{
				FTransformDouble localTrans = UKismetMathLibrary.Conv_TransformToTransformDouble(transforms.Get(num));
				HangSingleWeapon(characterWeapon, sockets[num], localTrans, lerpTime > 0f);
				HideWeaponInternal(characterWeapon, hide: false, withEffect: true, bNormaState: true, EWeaponExtraVisibleType.LowCustom, "ChangeWeaponHangState");
				if (characterWeapon.BattleEffectId.HasValue && characterWeapon.BattleEffectId > 0)
				{
					ActorComp.Actor.CharRenderingComponent.RemoveMaterialControllerData(characterWeapon.BattleEffectId.Value);
					characterWeapon.BattleEffectId = 0;
				}
				num++;
			}
			break;
		}
		}
		return true;
	}

	public void HideWeapon(int index, bool hide, bool withEffect, bool bNormaState = false, EWeaponExtraVisibleType extraType = EWeaponExtraVisibleType.LowCustom, string source = "Unknown")
	{
		HideWeaponOrders.Add(new HideWeaponOrder(index, hide, withEffect, bNormaState, extraType));
	}

	private void ClearHideWeaponWithEffectState()
	{
		for (int i = 0; i < HideWeaponOrders.Count; i++)
		{
			HideWeaponOrders[i].WithEffect = false;
		}
	}

	private void UpdateWeaponBuffEffectsHiddenInGame()
	{
		if (WeaponMesh?.CharacterWeapons != null)
		{
			CharacterActorComponent? actorComp = ActorComp;
			bool flag = (actorComp != null && ((AActor)actorComp.Actor).bHidden) || !((EntityComponent)this).Active;
			CharacterWeapon[] characterWeapons = WeaponMesh.CharacterWeapons;
			foreach (CharacterWeapon characterWeapon in characterWeapons)
			{
				characterWeapon.SetBuffEffectsHiddenInGame(flag || characterWeapon.WeaponHidden);
			}
		}
	}

	private bool HideWeaponInternal(CharacterWeapon weapon, bool hide, bool withEffect = true, bool bNormaState = true, EWeaponExtraVisibleType extraType = EWeaponExtraVisibleType.LowCustom, string reason = "Unknown")
	{
		bool flag = (CurrentHangState == 0 && GotHideTags.Count > 0) || weapon.VisibleHelper.RequestAndUpdateHiddenInGame(hide, bNormaState, extraType);
		if (flag == weapon.WeaponHidden)
		{
			return false;
		}
		if (hide & flag)
		{
			weapon.ReleaseHideEffect();
		}
		((USceneComponent)weapon.Mesh).SetHiddenInGame(flag, true);
		if (flag && weapon.Mesh is USkeletalMeshComponent)
		{
			UMeshComponent mesh = weapon.Mesh;
			UKuroAnimLibrary.EndAnimNotifyStates(((USkeletalMeshComponent)((mesh is USkeletalMeshComponent) ? mesh : null)).GetAnimInstance());
		}
		bool weaponHidden = weapon.WeaponHidden;
		weapon.WeaponHidden = flag;
		if ((hide & flag & withEffect) && !weaponHidden && !NoHideWeaponEffect)
		{
			weapon.ShowHideEffect(ActorComp?.GetReplaceEffect("/Game/Aki/Effect/EffectGroup/Common/DA_Fx_Group_WeaponEnd.DA_Fx_Group_WeaponEnd"));
		}
		weapon.SetBuffEffectsHiddenInGame(hide & flag);
		UpdateWeaponSceneInteractEnable(weapon);
		return true;
	}

	public void RegisterCharacterDropWeaponEvent(int weaponConfigId)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		AiWeaponConfigId = weaponConfigId;
		CacheAiSocketItem = AiWeaponModel.Instance.GetWeaponConfigByConfigId(weaponConfigId, ((EntityComponent)this).Entity);
		AddWeaponTag(CacheAiSocketItem.Tag);
		EventSystem.Instance.AddWithTarget(((EntityComponent)this).Entity, EEventName.CharOnRoleDeadTargetSelf, CharacterDeadDropWeapon);
	}

	public void UnRegisterCharacterDropWeaponEvent()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		if (AiWeaponConfigId != 0)
		{
			CacheAiSocketItem = AiWeaponModel.Instance.GetWeaponConfigByConfigId(AiWeaponConfigId, ((EntityComponent)this).Entity);
			RemoveWeaponTag(CacheAiSocketItem.Tag);
			AiWeaponConfigId = 0;
			EventSystem.Instance.RemoveWithTarget(((EntityComponent)this).Entity, EEventName.CharOnRoleDeadTargetSelf, CharacterDeadDropWeapon);
		}
	}

	public void ReceiveCharacterKnockUpDropWeapon()
	{
		AiWeaponModel.Instance.Net.SendDiscardWeaponPush(this);
	}

	private void ReceiveRoleDeadDropWeapon()
	{
		if (AiWeaponConfigId != 0)
		{
			AiWeaponModel.Instance.Net.SendDiscardWeaponPush(this);
		}
	}

	private void AddWeaponTag(FGameplayTag tag)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		int num = GameplayTagExtensions.TagId(tag);
		if (TagComp == null)
		{
			Log.Instance.Error((ELogModule)29, (ELogAuthor)58, "怪物添加Tag 的TagComponent组件为初始化完成，请检查MonsterEntity的组件start顺序", default(ReadOnlySpan<(string, object)>));
		}
		if (num != 0 && !TagComp.HasTag(num))
		{
			TagComp.AddTag(num);
		}
	}

	private void RemoveWeaponTag(FGameplayTag tag)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (((EntityComponent)TagComp).Active)
		{
			TagComp.RemoveTag(GameplayTagExtensions.TagId(tag));
		}
	}

	public void ResetWeaponTag()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		CacheAiSocketItem = AiWeaponModel.Instance.GetWeaponConfigByConfigId(AiWeaponConfigId, ((EntityComponent)this).Entity);
		if (!((UnrealScriptStructProxy)(object)CacheAiSocketItem == (UnrealScriptStructProxy)null))
		{
			AddWeaponTag(CacheAiSocketItem.Tag);
		}
	}

	public int GetWeaponBreachLevel()
	{
		if (WeaponEquipInfo != null)
		{
			return WeaponEquipInfo.WeaponBreachLevel;
		}
		return -1;
	}

	public void InitWeaponVisibleData()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		Nullable weaponVisibleConfig = WeaponComponentConfig.Instance.GetWeaponVisibleConfig(((EntityComponent)this).Entity);
		if (weaponVisibleConfig.HasValue)
		{
			int num = 0;
			WeaponVisibleConfig value = weaponVisibleConfig.Value;
			int[] array = value.BaseType();
			value = weaponVisibleConfig.Value;
			string[] array2 = value.VisibleTags();
			value = weaponVisibleConfig.Value;
			string[] array3 = value.HiddenTags();
			CharacterWeapon[] characterWeapons = WeaponMesh.CharacterWeapons;
			foreach (CharacterWeapon obj in characterWeapons)
			{
				EWeaponBaseVisibleType normalType = ((num < array.Length) ? ((EWeaponBaseVisibleType)array[num]) : EWeaponBaseVisibleType.Normal);
				string visibleTagNames = ((num < array.Length && num < array2.Length) ? array2[num] : "");
				string hiddenTagNames = ((num < array.Length && num < array3.Length) ? array3[num] : "");
				obj.VisibleHelper.InitBaseTable(normalType);
				obj.VisibleHelper.InitTagHelper(TagComp, visibleTagNames, WeaponVisibleCallBack, hiddenTagNames, WeaponHiddenCallBack);
				num++;
			}
		}
	}

	private void InitWeaponHideData()
	{
		CreatureDataComponent creatureData = ActorComp.CreatureData;
		int baseRoleId = RoleConfig.Instance.GetBaseRoleId(creatureData.GetRoleId());
		int[] hideWeaponTags = WeaponComponentConfig.Instance.GetHideWeaponTags(baseRoleId);
		OnTagExistWeaponHideTasks = new ITagTask[hideWeaponTags.Length];
		int num = 0;
		int[] array = hideWeaponTags;
		foreach (int value in array)
		{
			ITagTask tagTask = TagComp.ListenForTagAddOrRemove(value, OnTagExistHideWeapon);
			if (tagTask != null)
			{
				OnTagExistWeaponHideTasks[num++] = tagTask;
			}
		}
	}

	private void InitHuluHideData()
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		if (!IsRole)
		{
			return;
		}
		CreatureDataComponent creatureData = ActorComp.CreatureData;
		HideHuluConfig = creatureData.GetModelConfig().隐藏葫芦;
		if (!HideHuluConfig)
		{
			Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(creatureData.GetRoleId());
			int hideHuluConfig;
			if (!roleConfig.HasValue)
			{
				hideHuluConfig = 0;
			}
			else
			{
				RoleInfo valueOrDefault = roleConfig.GetValueOrDefault();
				hideHuluConfig = (valueOrDefault.HideHuLu ? 1 : 0);
			}
			HideHuluConfig = (byte)hideHuluConfig != 0;
		}
	}

	public void InitDebugWeaponVisibleDataById(int configId)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		Nullable weaponVisibleConfigById = WeaponComponentConfig.Instance.GetWeaponVisibleConfigById(configId);
		int num = 0;
		WeaponVisibleConfig value = weaponVisibleConfigById.Value;
		int[] array = value.BaseType();
		value = weaponVisibleConfigById.Value;
		string[] array2 = value.VisibleTags();
		value = weaponVisibleConfigById.Value;
		string[] array3 = value.HiddenTags();
		CharacterWeapon[] characterWeapons = WeaponMesh.CharacterWeapons;
		foreach (CharacterWeapon obj in characterWeapons)
		{
			EWeaponBaseVisibleType normalType = ((num < array.Length) ? ((EWeaponBaseVisibleType)array[num]) : EWeaponBaseVisibleType.Normal);
			string visibleTagNames = ((num < array.Length && num < array2.Length) ? array2[num] : "");
			string hiddenTagNames = ((num < array.Length && num < array3.Length) ? array3[num] : "");
			obj.VisibleHelper.InitBaseTable(normalType);
			obj.VisibleHelper.InitTagHelper(TagComp, visibleTagNames, WeaponVisibleCallBack, hiddenTagNames, WeaponHiddenCallBack);
			num++;
		}
		HideWeapon(-1, hide: true, withEffect: false, bNormaState: false, EWeaponExtraVisibleType.LowCustom, "InitWeaponVisibleData");
		HideWeaponAfterWeaponInDelay = null;
	}

	public void ClearWeaponVisibleData()
	{
		if (WeaponMesh?.CharacterWeapons != null)
		{
			CharacterWeapon[] characterWeapons = WeaponMesh.CharacterWeapons;
			for (int i = 0; i < characterWeapons.Length; i++)
			{
				characterWeapons[i].VisibleHelper.ClearTagHelper();
			}
		}
	}

	public void SetWeaponVisibleByTag(CharacterWeapon weapon, bool tagExist, bool visibleWhenExist)
	{
		if (tagExist)
		{
			HideWeapon(weapon.Index, !visibleWhenExist, withEffect: true, bNormaState: false, EWeaponExtraVisibleType.ExtraTag, "SetWeaponVisibleByTag-TagExist");
		}
		else
		{
			HideWeapon(weapon.Index, visibleWhenExist, withEffect: true, bNormaState: false, EWeaponExtraVisibleType.ExtraTag, "SetWeaponVisibleByTag-TagNotExist");
		}
	}

	public string GetCurrentWeaponEquipDebugInfo()
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		string text = "";
		string text2 = text;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(54, 3);
		defaultInterpolatedStringHandler.AppendLiteral("[武器组件]{ weaponId: ");
		defaultInterpolatedStringHandler.AppendFormatted(WeaponEquipInfo.WeaponId);
		defaultInterpolatedStringHandler.AppendLiteral(", 'WeaponBreachLevel:' ");
		defaultInterpolatedStringHandler.AppendFormatted(WeaponEquipInfo.WeaponBreachLevel);
		defaultInterpolatedStringHandler.AppendLiteral(", models:");
		WeaponConf value = WeaponEquipInfo._WeaponConfig.Value;
		defaultInterpolatedStringHandler.AppendFormatted(string.Join(",", value.Models()));
		defaultInterpolatedStringHandler.AppendLiteral("  }\n");
		text = text2 + defaultInterpolatedStringHandler.ToStringAndClear();
		CharacterWeapon[] characterWeapons = WeaponMesh.CharacterWeapons;
		foreach (CharacterWeapon characterWeapon in characterWeapons)
		{
			UMeshComponent mesh = characterWeapon.Mesh;
			USkeletalMeshComponent val = (USkeletalMeshComponent)(object)((mesh is USkeletalMeshComponent) ? mesh : null);
			string text3 = text;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(71, 4);
			defaultInterpolatedStringHandler.AppendLiteral("[武器组件]{ weaponMesh: ");
			defaultInterpolatedStringHandler.AppendFormatted((val != null) ? ((UnrealUObject)((USkinnedMeshComponent)val).SkeletalMesh).GetName() : null);
			defaultInterpolatedStringHandler.AppendLiteral(", AnimInstance: ");
			object value2;
			if (val == null)
			{
				value2 = null;
			}
			else
			{
				UAnimInstance animInstance = val.GetAnimInstance();
				value2 = ((animInstance != null) ? ((UnrealUObject)animInstance).GetName() : null);
			}
			defaultInterpolatedStringHandler.AppendFormatted((string?)value2);
			defaultInterpolatedStringHandler.AppendLiteral(", BattleSocket: ");
			defaultInterpolatedStringHandler.AppendFormatted(characterWeapon.BattleSocket);
			defaultInterpolatedStringHandler.AppendLiteral(", NormalSocket: ");
			defaultInterpolatedStringHandler.AppendFormatted(characterWeapon.NormalSocket);
			defaultInterpolatedStringHandler.AppendLiteral(" }\n");
			text = text3 + defaultInterpolatedStringHandler.ToStringAndClear();
		}
		return text;
	}

	public CharacterWeaponMesh GetWeaponMesh()
	{
		return WeaponMesh;
	}

	public bool IsCurrentWeaponHideEffectPlaying()
	{
		EffectSystem instance = EffectSystem.Instance;
		CharacterWeaponMesh? weaponMesh = WeaponMesh;
		if (!instance.IsValid(((weaponMesh == null || !(weaponMesh.CharacterWeapons?.Length > 0)) ? ((int?)null) : WeaponMesh.CharacterWeapons[0]?.WeaponHideEffect).GetValueOrDefault()))
		{
			return false;
		}
		EffectSystem instance2 = EffectSystem.Instance;
		CharacterWeaponMesh? weaponMesh2 = WeaponMesh;
		return instance2.IsPlaying(((weaponMesh2 == null || !(weaponMesh2.CharacterWeapons?.Length > 0)) ? ((int?)null) : WeaponMesh.CharacterWeapons[0]?.WeaponHideEffect).GetValueOrDefault());
	}

	private void UpdateWeaponEffectTag()
	{
		if (!IsRoleOrRoleMonster || WeaponMesh?.CharacterWeapons == null)
		{
			return;
		}
		CharacterWeapon[] characterWeapons = WeaponMesh.CharacterWeapons;
		foreach (CharacterWeapon characterWeapon in characterWeapons)
		{
			if (!characterWeapon.WeaponHidden && EffectSystem.Instance.IsValid(characterWeapon.WeaponHideEffect) && EffectSystem.Instance.IsPlaying(characterWeapon.WeaponHideEffect))
			{
				if (!TagComp.HasTag(GameplayTagDefine.EGameplayTagId["装备.武器.武器状态.武器在逐渐显示中时"]))
				{
					TagComp.AddTag(GameplayTagDefine.EGameplayTagId["装备.武器.武器状态.武器在逐渐显示中时"]);
				}
			}
			else if (TagComp.HasTag(GameplayTagDefine.EGameplayTagId["装备.武器.武器状态.武器在逐渐显示中时"]))
			{
				TagComp.RemoveTag(GameplayTagDefine.EGameplayTagId["装备.武器.武器状态.武器在逐渐显示中时"]);
			}
		}
	}

	private void RefreshSoarWing()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected Obj, but got Unknown
		RefreshSoarWingHandle = TimerSystem.Instance.Next((TTimerAction)((float delta) =>
		{
			USkeletalMeshComponent? soarWing = SoarWing;
			if (soarWing != null)
			{
				((USceneComponent)soarWing).SetHiddenInGame(!CheckSoarWingVisibility(), false);
			}
			RefreshSoarWingHandle = null;
		}), (Stat)null, (string)null);
	}

	private bool CheckSoarWingVisibility()
	{
		CharacterUnifiedStateComponent? unifiedStateComp = UnifiedStateComp;
		if (unifiedStateComp == null || unifiedStateComp.MoveState != ECharMoveState.Soar)
		{
			return false;
		}
		CharacterGlideComponent component = ((EntityComponent)this).Entity.GetComponent<CharacterGlideComponent>();
		if (component != null && component.CurrentSoarType == ESoarType.Roam)
		{
			return false;
		}
		return true;
	}

	private void InitWeaponSceneInteract()
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		CharacterActorComponent? actorComp = ActorComp;
		if (actorComp == null || !actorComp.IsAutonomousProxy)
		{
			return;
		}
		WeaponEquipInfo? weaponEquipInfo = WeaponEquipInfo;
		int? num;
		if (weaponEquipInfo == null)
		{
			num = null;
		}
		else
		{
			ref Nullable weaponConfig = ref weaponEquipInfo._WeaponConfig;
			if (!weaponConfig.HasValue)
			{
				num = null;
			}
			else
			{
				WeaponConf valueOrDefault = weaponConfig.GetValueOrDefault();
				num = valueOrDefault.WeaponType;
			}
		}
		int? num2 = num;
		if (!num2.HasValue)
		{
			return;
		}
		CharacterWeaponMesh? weaponMesh = WeaponMesh;
		if (weaponMesh != null)
		{
			weaponMesh.CharacterWeapons[0].InitWeaponSceneInteract(num2.Value);
		}
		if (num2 == 3 || num2 == 4)
		{
			CharacterWeaponMesh? weaponMesh2 = WeaponMesh;
			if (weaponMesh2 != null)
			{
				weaponMesh2.CharacterWeapons[1].InitWeaponSceneInteract(num2.Value + 100);
			}
		}
	}

	private void UpdateWeaponSceneInteractEnable(CharacterWeapon? weapon = null)
	{
		if (weapon != null && weapon.SceneInteractWeaponType > 0)
		{
			weapon.UpdateSceneInteractEnable(CurrentHangState != 0);
		}
	}

	public bool SetEquipWeaponModelsLoaded(IWeaponResource[] resources, bool checkWeaponsMatch)
	{
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		if (checkWeaponsMatch && resources.Length != WeaponMesh.CharacterWeapons.Length)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Id", TempEntityConfig);
			buffer[1] = ("Resources", resources);
			instance.Error((ELogModule)29, (ELogAuthor)68, "角色配置武器(Loaded)失败 蓝图武器component数量与资源数量不配置", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		ECharacterControllerCaseType eCharacterControllerCaseType = ECharacterControllerCaseType.WeaponCase0;
		for (int i = 0; i < CacheIndex; i++)
		{
			ActorComp.Actor.CharRenderingComponent.RemoveComponentByCase(eCharacterControllerCaseType);
			eCharacterControllerCaseType++;
		}
		int num = 0;
		int num2 = Math.Min(resources.Length, WeaponMesh.CharacterWeapons.Length);
		NoHideWeaponEffect = false;
		for (int j = 0; j < num2; j++)
		{
			IWeaponResource weaponResource = resources[j];
			NoHideWeaponEffect = (NoHideWeaponEffect ? NoHideWeaponEffect : noHideEffectWeaponIds.Contains(weaponResource.ModelId));
			UMeshComponent mesh = WeaponMesh.CharacterWeapons[num].Mesh;
			if (!(mesh is USkeletalMeshComponent))
			{
				num++;
				continue;
			}
			ECharacterControllerCaseType caseType = (ECharacterControllerCaseType)(1 + (byte)num);
			USkeletalMesh mesh2 = weaponResource.Mesh;
			UClass animClass = weaponResource.AnimClass;
			if (mesh2 == null)
			{
				num++;
				continue;
			}
			int numMaterials = ((UPrimitiveComponent)mesh).GetNumMaterials();
			for (int k = 0; k < numMaterials; k++)
			{
				((UPrimitiveComponent)mesh).SetMaterial(k, (UMaterialInterface)null);
			}
			TArray<FSkeletalMaterial> materials = mesh2.Materials;
			int num3 = materials.Num();
			((USkeletalMeshComponent)((mesh is USkeletalMeshComponent) ? mesh : null)).SetAnimClass(default(UClassStackOnlyPtr));
			((USkinnedMeshComponent)((mesh is USkeletalMeshComponent) ? mesh : null)).SetSkeletalMesh(mesh2, true);
			for (int l = 0; l < num3; l++)
			{
				((UPrimitiveComponent)mesh).SetMaterial(l, materials.Get(l).MaterialInterface);
			}
			if (animClass != null)
			{
				((USkeletalMeshComponent)((mesh is USkeletalMeshComponent) ? mesh : null)).SetAnimClass(animClass.ClassStackOnlyPtr);
			}
			ActorComp.Actor.CharRenderingComponent.AddComponentByCase(caseType, mesh);
			EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.CharacterWeaponLoaded, ((UnrealUObject)mesh).GetName());
			num++;
		}
		CacheIndex = num;
		if (ActorComp.CreatureData.GetWeaponSkinId() > 0)
		{
			TagComp?.AddTag(skinTag);
		}
		else
		{
			TagComp?.RemoveTag(skinTag);
		}
		return true;
	}

	public void ClearEquipWeaponModels()
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		ECharacterControllerCaseType eCharacterControllerCaseType = ECharacterControllerCaseType.WeaponCase0;
		int num = 0;
		for (int i = 0; i < CacheIndex; i++)
		{
			ActorComp.Actor.CharRenderingComponent.RemoveComponentByCase(eCharacterControllerCaseType);
			eCharacterControllerCaseType++;
			UMeshComponent mesh = WeaponMesh.CharacterWeapons[num].Mesh;
			if (mesh is USkeletalMeshComponent)
			{
				((USkinnedMeshComponent)((mesh is USkeletalMeshComponent) ? mesh : null)).SetSkeletalMesh((USkeletalMesh)null, true);
				((USkeletalMeshComponent)((mesh is USkeletalMeshComponent) ? mesh : null)).SetAnimClass(default(UClassStackOnlyPtr));
			}
			num++;
		}
		CacheIndex = 0;
		NoHideWeaponEffect = false;
		ShowWeaponAfterHide = false;
		TagComp?.RemoveTag(skinTag);
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		//IL_0528: Unknown result type (might be due to invalid IL or missing references)
		//IL_052d: Unknown result type (might be due to invalid IL or missing references)
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		CharacterWeaponComponent characterWeaponComponent = (CharacterWeaponComponent)(object)componentTemplate;
		if (characterWeaponComponent.noHideEffectWeaponIds != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject<int>(noHideEffectWeaponIds), "noHideEffectWeaponIds"))
		{
			return false;
		}
		skinTag = characterWeaponComponent.skinTag;
		if (characterWeaponComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (characterWeaponComponent.AnimComp == null)
		{
			AnimComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AnimComp), "AnimComp"))
		{
			return false;
		}
		if (characterWeaponComponent.TagComp == null)
		{
			TagComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagComp), "TagComp"))
		{
			return false;
		}
		if (characterWeaponComponent.AudioComp == null)
		{
			AudioComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AudioComp), "AudioComp"))
		{
			return false;
		}
		if (characterWeaponComponent.UnifiedStateComp == null)
		{
			UnifiedStateComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)UnifiedStateComp), "UnifiedStateComp"))
		{
			return false;
		}
		if (characterWeaponComponent.Hulu == null)
		{
			Hulu = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)Hulu), "Hulu"))
		{
			return false;
		}
		HuluId = characterWeaponComponent.HuluId;
		HideHuluConfig = characterWeaponComponent.HideHuluConfig;
		HuluHideEffect = characterWeaponComponent.HuluHideEffect;
		HideHuluWhenGliding = characterWeaponComponent.HideHuluWhenGliding;
		if (characterWeaponComponent.Paragliding == null)
		{
			Paragliding = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)Paragliding), "Paragliding"))
		{
			return false;
		}
		ParaglidingIsOpen = characterWeaponComponent.ParaglidingIsOpen;
		ParaglidingIsHover = characterWeaponComponent.ParaglidingIsHover;
		ParaglidingIsAscent = characterWeaponComponent.ParaglidingIsAscent;
		if (characterWeaponComponent.SoarWing == null)
		{
			SoarWing = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SoarWing), "SoarWing"))
		{
			return false;
		}
		if ((UnrealScriptStructProxy)(object)characterWeaponComponent.SoarWingConfig == (UnrealScriptStructProxy)null)
		{
			SoarWingConfig = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SoarWingConfig), "SoarWingConfig"))
		{
			return false;
		}
		CurrentHangStateInternal = characterWeaponComponent.CurrentHangStateInternal;
		if (characterWeaponComponent.WeaponMesh == null)
		{
			WeaponMesh = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)WeaponMesh), "WeaponMesh"))
		{
			return false;
		}
		LerpTimeLength = characterWeaponComponent.LerpTimeLength;
		CurrentLerpTime = characterWeaponComponent.CurrentLerpTime;
		if (characterWeaponComponent.WeaponInEffectDelay == null)
		{
			WeaponInEffectDelay = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)WeaponInEffectDelay), "WeaponInEffectDelay"))
		{
			return false;
		}
		if (characterWeaponComponent.HideWeaponAfterWeaponInDelay == null)
		{
			HideWeaponAfterWeaponInDelay = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)HideWeaponAfterWeaponInDelay), "HideWeaponAfterWeaponInDelay"))
		{
			return false;
		}
		IsRole = characterWeaponComponent.IsRole;
		IsRoleOrRoleMonster = characterWeaponComponent.IsRoleOrRoleMonster;
		if (characterWeaponComponent.HideWeaponOrders != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)HideWeaponOrders), "HideWeaponOrders"))
		{
			return false;
		}
		AiItemMarkId = characterWeaponComponent.AiItemMarkId;
		AiWeaponConfigId = characterWeaponComponent.AiWeaponConfigId;
		if ((UnrealScriptStructProxy)(object)characterWeaponComponent.CacheAiSocketItem == (UnrealScriptStructProxy)null)
		{
			CacheAiSocketItem = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CacheAiSocketItem), "CacheAiSocketItem"))
		{
			return false;
		}
		if ((UnrealScriptStructProxy)(object)characterWeaponComponent.TempSocketItem == (UnrealScriptStructProxy)null)
		{
			TempSocketItem = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TempSocketItem), "TempSocketItem"))
		{
			return false;
		}
		if ((UnrealScriptStructProxy)(object)characterWeaponComponent.TempEntityConfig == (UnrealScriptStructProxy)null)
		{
			TempEntityConfig = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TempEntityConfig), "TempEntityConfig"))
		{
			return false;
		}
		CacheIndex = characterWeaponComponent.CacheIndex;
		ParaglidingTag = characterWeaponComponent.ParaglidingTag;
		if (characterWeaponComponent.OnParaglidingChangedTask == null)
		{
			OnParaglidingChangedTask = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)OnParaglidingChangedTask), "OnParaglidingChangedTask"))
		{
			return false;
		}
		if (characterWeaponComponent.OnGlidingChangedTask == null)
		{
			OnGlidingChangedTask = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)OnGlidingChangedTask), "OnGlidingChangedTask"))
		{
			return false;
		}
		if (characterWeaponComponent.OnGlidingHoverChangedTask == null)
		{
			OnGlidingHoverChangedTask = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)OnGlidingHoverChangedTask), "OnGlidingHoverChangedTask"))
		{
			return false;
		}
		if (characterWeaponComponent.OnTagExistWeaponHideTasks == null)
		{
			OnTagExistWeaponHideTasks = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)OnTagExistWeaponHideTasks), "OnTagExistWeaponHideTasks"))
		{
			return false;
		}
		HuluPositionState = characterWeaponComponent.HuluPositionState;
		if (characterWeaponComponent.OnHuluGlidingShowChangedTask == null)
		{
			OnHuluGlidingShowChangedTask = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)OnHuluGlidingShowChangedTask), "OnHuluGlidingShowChangedTask"))
		{
			return false;
		}
		if (characterWeaponComponent.OnHuluEffectShowChangedTask == null)
		{
			OnHuluEffectShowChangedTask = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)OnHuluEffectShowChangedTask), "OnHuluEffectShowChangedTask"))
		{
			return false;
		}
		if (characterWeaponComponent.OnHuluShowChangedTask == null)
		{
			OnHuluShowChangedTask = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)OnHuluShowChangedTask), "OnHuluShowChangedTask"))
		{
			return false;
		}
		HuluShowMaterialData = characterWeaponComponent.HuluShowMaterialData;
		if (characterWeaponComponent.WeaponScaleVector != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)WeaponScaleVector), "WeaponScaleVector"))
		{
			return false;
		}
		HangTransform = characterWeaponComponent.HangTransform;
		NoHideWeaponEffect = characterWeaponComponent.NoHideWeaponEffect;
		WeaponSwitchTime = characterWeaponComponent.WeaponSwitchTime;
		ShowWeaponAfterHide = characterWeaponComponent.ShowWeaponAfterHide;
		if (characterWeaponComponent.WeaponEquipInfo == null)
		{
			WeaponEquipInfo = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)WeaponEquipInfo), "WeaponEquipInfo"))
		{
			return false;
		}
		if (characterWeaponComponent.GotHideTags != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject<int>(GotHideTags), "GotHideTags"))
		{
			return false;
		}
		if (characterWeaponComponent.LoadSkeletalMeshHandles != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject<int>(LoadSkeletalMeshHandles), "LoadSkeletalMeshHandles"))
		{
			return false;
		}
		if (characterWeaponComponent.AppliedSkinBuffIds != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject<long>(AppliedSkinBuffIds), "AppliedSkinBuffIds"))
		{
			return false;
		}
		if (characterWeaponComponent.RefreshSoarWingHandle == null)
		{
			RefreshSoarWingHandle = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)RefreshSoarWingHandle), "RefreshSoarWingHandle"))
		{
			return false;
		}
		return true;
	}

	public CharacterWeaponComponent()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
	}
}
