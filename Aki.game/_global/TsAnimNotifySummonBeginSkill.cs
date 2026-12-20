using System;
using System.Runtime.CompilerServices;
using Aki.Protocol.Summon;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialController;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AnimNotify/TsAnimNotifySummonBeginSkill.TsAnimNotifySummonBeginSkill_C")]
public class TsAnimNotifySummonBeginSkill : TsAnimNotifyBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AnimNotify/TsAnimNotifySummonBeginSkill.TsAnimNotifySummonBeginSkill_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_SummonIndex;

	private static int __PropertyOffset_ActionSetLocation;

	private SSkillBehaviorAction? _ActionSetLocation;

	private static int __PropertyOffset_ActionSetRotation;

	private SSkillBehaviorAction? _ActionSetRotation;

	private static int __PropertyOffset_RequireSummonerSkill;

	private static int __PropertyOffset_SkillId;

	private static int __PropertyOffset_ClearSummonerVelocity;

	private static int __PropertyOffset_EnableEntity;

	private static int __PropertyOffset_SyncHitStop;

	private static int __PropertyOffset_HideOnSkillEnd;

	private static int __PropertyOffset_HideOnTagCondition;

	private static int __PropertyOffset_Tags;

	private FGameplayTagContainer? _Tags;

	private static int __PropertyOffset_AnyTag;

	private static int __PropertyOffset_ReverseTagCondition;

	private static int __PropertyOffset_HideOnDistanceCondition;

	private static int __PropertyOffset_IgnoreZ;

	private static int __PropertyOffset_DistanceComparison;

	private static int __PropertyOffset_Distance;

	private static int __PropertyOffset_DistanceRangeMin;

	private static int __PropertyOffset_DistanceRangeMax;

	private static int __PropertyOffset_ReverseDistanceCondition;

	private static int __PropertyOffset_HideOnResummon;

	private static int __PropertyOffset_BlendOnResummon;

	private static int __PropertyOffset_ResummonBlendTime;

	private static int __PropertyOffset_SkillEndHideDelay;

	private static int __PropertyOffset_StartMaterial;

	private static int __PropertyOffset_StartEffect;

	private TSoftObjectPtr<UEffectModelBase>? _StartEffect;

	private static int __PropertyOffset_EndMaterial;

	private static int __PropertyOffset_EndEffect;

	private TSoftObjectPtr<UEffectModelBase>? _EndEffect;

	private static int __PropertyOffset_EffectLocationOffset;

	private static int __PropertyOffset_HideOnSummonerSkillEnd;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe int SummonIndex
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_SummonIndex);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_SummonIndex) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public SSkillBehaviorAction ActionSetLocation
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ActionSetLocation ?? (_ActionSetLocation = new SSkillBehaviorAction(((UnrealObject)this).NativePtr + __PropertyOffset_ActionSetLocation, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SSkillBehaviorAction.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_ActionSetLocation, (value != null) ? ((UnrealObject)value).NativePtr : 0, 1, false);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public SSkillBehaviorAction ActionSetRotation
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ActionSetRotation ?? (_ActionSetRotation = new SSkillBehaviorAction(((UnrealObject)this).NativePtr + __PropertyOffset_ActionSetRotation, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SSkillBehaviorAction.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_ActionSetRotation, (value != null) ? ((UnrealObject)value).NativePtr : 0, 1, false);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool RequireSummonerSkill
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_RequireSummonerSkill);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_RequireSummonerSkill) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe int SkillId
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_SkillId);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_SkillId) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool ClearSummonerVelocity
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ClearSummonerVelocity);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ClearSummonerVelocity) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool EnableEntity
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableEntity);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableEntity) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool SyncHitStop
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_SyncHitStop);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_SyncHitStop) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool HideOnSkillEnd
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_HideOnSkillEnd);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_HideOnSkillEnd) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool HideOnTagCondition
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_HideOnTagCondition);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_HideOnTagCondition) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public FGameplayTagContainer Tags
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FGameplayTagContainer obj = _Tags;
			if (obj == null)
			{
				FGameplayTagContainer val = new FGameplayTagContainer(((UnrealObject)this).NativePtr + __PropertyOffset_Tags, (UnrealObject)(object)this);
				FGameplayTagContainer val2 = val;
				_Tags = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FGameplayTagContainer.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_Tags, (value != null) ? ((UnrealObject)value).NativePtr : 0, 1, false);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool AnyTag
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_AnyTag);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_AnyTag) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool ReverseTagCondition
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ReverseTagCondition);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ReverseTagCondition) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool HideOnDistanceCondition
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_HideOnDistanceCondition);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_HideOnDistanceCondition) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool IgnoreZ
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IgnoreZ);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IgnoreZ) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe TEnumAsByte<ESkillBehaviorComparisonLogic> DistanceComparison
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<ESkillBehaviorComparisonLogic>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_DistanceComparison));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_DistanceComparison), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float Distance
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Distance);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Distance) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float DistanceRangeMin
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DistanceRangeMin);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DistanceRangeMin) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float DistanceRangeMax
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DistanceRangeMax);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DistanceRangeMax) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool ReverseDistanceCondition
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ReverseDistanceCondition);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ReverseDistanceCondition) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool HideOnResummon
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_HideOnResummon);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_HideOnResummon) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool BlendOnResummon
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlendOnResummon);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlendOnResummon) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float ResummonBlendTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ResummonBlendTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ResummonBlendTime) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float SkillEndHideDelay
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SkillEndHideDelay);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SkillEndHideDelay) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe PD_CharacterControllerData_C? StartMaterial
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<PD_CharacterControllerData_C>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_StartMaterial));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_StartMaterial), (IUnrealUObject)(object)value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TSoftObjectPtr<UEffectModelBase> StartEffect
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _StartEffect ?? (_StartEffect = new TSoftObjectPtr<UEffectModelBase>(((UnrealObject)this).NativePtr + __PropertyOffset_StartEffect, (UnrealObject)(object)this));
		}
		set
		{
			FSoftObjectPtr.NativeCopy((value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, ((UnrealObject)this).NativePtr + __PropertyOffset_StartEffect, 1);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe PD_CharacterControllerData_C? EndMaterial
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<PD_CharacterControllerData_C>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_EndMaterial));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_EndMaterial), (IUnrealUObject)(object)value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TSoftObjectPtr<UEffectModelBase> EndEffect
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _EndEffect ?? (_EndEffect = new TSoftObjectPtr<UEffectModelBase>(((UnrealObject)this).NativePtr + __PropertyOffset_EndEffect, (UnrealObject)(object)this));
		}
		set
		{
			FSoftObjectPtr.NativeCopy((value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, ((UnrealObject)this).NativePtr + __PropertyOffset_EndEffect, 1);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe FVector EffectLocationOffset
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_EffectLocationOffset));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_EffectLocationOffset), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool HideOnSummonerSkillEnd
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_HideOnSummonerSkillEnd);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_HideOnSummonerSkillEnd) = value;
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override bool K2_Notify(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAnimNotifySummonBeginSkill) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_Notify"), StaticClass(), ref num, ref num2))
		{
			return K2_Notify_Implementation(meshComp, animation);
		}
		__K2_Notify_FunctionParams* ptr = (__K2_Notify_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__K2_Notify_FunctionParams)ptr).MeshComp = ((meshComp != null) ? ((UnrealObject)meshComp).NativePtr : 0);
		((__K2_Notify_FunctionParams)ptr).Animation = ((animation != null) ? ((UnrealObject)animation).NativePtr : 0);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		bool _Result = ((__K2_Notify_FunctionParams)ptr).__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected virtual bool K2_Notify_Implementation(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation)
	{
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		AActor val = ((meshComp != null) ? ((UActorComponent)meshComp).GetOwner() : null);
		if (val == null || !(val is TsBaseCharacter))
		{
			return false;
		}
		if ((UnrealScriptStructProxy)(object)ActionSetLocation == (UnrealScriptStructProxy)null || (UnrealScriptStructProxy)(object)ActionSetRotation == (UnrealScriptStructProxy)null)
		{
			return false;
		}
		TsBaseCharacter obj = val as TsBaseCharacter;
		object obj2;
		if (obj == null)
		{
			obj2 = null;
		}
		else
		{
			CharacterActorComponent? characterActorComponent = obj.CharacterActorComponent;
			obj2 = ((characterActorComponent != null) ? ((EntityComponent)characterActorComponent).Entity : null);
		}
		Entity val2 = (Entity)obj2;
		if (val2 == null || !((ObjectBase)val2).Valid)
		{
			return false;
		}
		CharacterSkillComponent component = val2.GetComponent<CharacterSkillComponent>();
		Skill skill = component?.CurrentSkill;
		if (component == null || (RequireSummonerSkill && skill == null))
		{
			return false;
		}
		EntityHandle summonedEntity = SummonedEntityUtil.GetSummonedEntity(val2, (ESummonType)2, SummonIndex);
		if (summonedEntity == null || !summonedEntity.Valid)
		{
			return false;
		}
		if (ClearSummonerVelocity)
		{
			val2.GetComponent<CharacterMoveComponent>()?.SetForceSpeed((IVector)(object)Vector.ZeroVectorProxy);
		}
		SkillBehaviorTransformParam param = new SkillBehaviorTransformParam
		{
			Entity = val2,
			SkillComponent = component,
			Skill = skill
		};
		return SummonedSkillUtil.UseSummonedSkill(val2, (Entity)(object)summonedEntity.Entity, new SummonedSkillConfig
		{
			SkillId = SkillId,
			Location = SkillBehaviorAction.CalculateLocation(ActionSetLocation, param),
			Rotation = SkillBehaviorAction.CalculateRotation(ActionSetRotation, param),
			EnableEntity = EnableEntity,
			SyncHitStop = SyncHitStop,
			HideOnSkillEnd = HideOnSkillEnd,
			HideOnSummonerSkillEnd = HideOnSummonerSkillEnd,
			HideOnTagCondition = HideOnTagCondition,
			Tags = GameplayTagUtils.ConvertFromUeContainer(Tags),
			AnyTag = AnyTag,
			ReverseTagCondition = ReverseTagCondition,
			HideOnDistanceCondition = HideOnDistanceCondition,
			IgnoreZ = IgnoreZ,
			DistanceComparison = TEnumAsByte<ESkillBehaviorComparisonLogic>.op_Implicit(DistanceComparison),
			Distance = Distance,
			DistanceRangeMin = DistanceRangeMin,
			DistanceRangeMax = DistanceRangeMax,
			ReverseDistanceCondition = ReverseDistanceCondition,
			HideOnResummon = HideOnResummon,
			BlendOnResummon = BlendOnResummon,
			ResummonBlendTime = ResummonBlendTime,
			SkillEndHideDelay = SkillEndHideDelay,
			StartMaterial = StartMaterial,
			StartEffect = StartEffect,
			EndMaterial = EndMaterial,
			EndEffect = EndEffect,
			EffectLocationOffset = EffectLocationOffset,
			Reason = "TsAnimNotifySummonBeginSkill"
		}, (Entity?)(object)component.SkillTarget?.Entity, skill);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override string GetNotifyName()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAnimNotifySummonBeginSkill) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("GetNotifyName"), StaticClass(), ref num, ref num2))
		{
			return ((UAnimNotify)this).GetNotifyName_Implementation();
		}
		__GetNotifyName_FunctionParams* ptr = (__GetNotifyName_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		string result = FString.ToString((void*)(&((__GetNotifyName_FunctionParams)ptr).__Result));
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return result;
	}

	protected override string GetNotifyName_Implementation()
	{
		return "召唤伴生物释放技能";
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AnimNotify/TsAnimNotifySummonBeginSkill.TsAnimNotifySummonBeginSkill_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsAnimNotifySummonBeginSkill()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsAnimNotifySummonBeginSkill(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsAnimNotifySummonBeginSkill(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe virtual void __CPPCALL_K2_Notify_Implementation(__K2_Notify_FunctionParams* __Params)
	{
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__K2_Notify_FunctionParams)__Params).MeshComp);
		UAnimSequenceBase orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimSequenceBase>(((__K2_Notify_FunctionParams)__Params).Animation);
		((__K2_Notify_FunctionParams)__Params).__Result = K2_Notify_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2);
	}

	protected unsafe virtual void __CPPCALL_GetNotifyName_Implementation(__GetNotifyName_FunctionParams* __Params)
	{
		FString.CopyFrom((void*)(&((__GetNotifyName_FunctionParams)__Params).__Result), ((UAnimNotify)this).GetNotifyName_Implementation());
	}
}
