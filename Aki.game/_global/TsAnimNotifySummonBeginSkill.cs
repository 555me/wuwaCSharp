using System;
using Aki.Protocol.Summon;
using AkiClient.Game.Aki.Character.BaseCharacter;
using Cysharp.Threading.Tasks;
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

	private static int __PropertyOffset_SkillId;

	private static int __PropertyOffset_EnableEntity;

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
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		AActor owner = ((UActorComponent)meshComp).GetOwner();
		if (owner == null || !(owner is TsBaseCharacter))
		{
			return false;
		}
		if ((UnrealScriptStructProxy)(object)ActionSetLocation == (UnrealScriptStructProxy)null || (UnrealScriptStructProxy)(object)ActionSetRotation == (UnrealScriptStructProxy)null)
		{
			return false;
		}
		TsBaseCharacter obj = owner as TsBaseCharacter;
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
		Entity val = (Entity)obj2;
		if (val == null || !((ObjectBase)val).Valid)
		{
			return false;
		}
		CharacterSkillComponent component = val.GetComponent<CharacterSkillComponent>();
		if (component == null || component.CurrentSkill == null)
		{
			return false;
		}
		EntityHandle summonedEntity = PhantomUtil.GetSummonedEntity(val, (ESummonType)2, SummonIndex);
		if (summonedEntity == null || !summonedEntity.Valid)
		{
			return false;
		}
		CharacterSkillComponent component2 = ((Entity)summonedEntity.Entity).GetComponent<CharacterSkillComponent>();
		if (component2 == null)
		{
			return false;
		}
		BeginSkillBehaviorActionParam param = new BeginSkillBehaviorActionParam
		{
			Entity = val,
			SkillComponent = component,
			Skill = component.CurrentSkill
		};
		FVectorDouble val2 = SkillBehaviorAction.CalculateLocation(ActionSetLocation, param);
		FRotator val3 = SkillBehaviorAction.CalculateRotation(ActionSetRotation, param);
		if (!val2.Equals(ref Vector.ZeroVectorDouble, 9.999999747378752E-05))
		{
			CharacterActorComponent component3 = ((Entity)summonedEntity.Entity).GetComponent<CharacterActorComponent>();
			CombatLog instance = CombatLog.Instance;
			WorldEntity? entity = summonedEntity.Entity;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("位置", val2);
			buffer[1] = ("旋转", val3);
			instance.Info(CombatLog.EDebugModule.Skill, (Entity?)(object)entity, "TsAnimNotifySummonBeginSkill.SetActorLocationAndRotation", buffer);
			component3.SetActorLocationAndRotation(val2, val3, "TsAnimNotifySummonBeginSkill.SetActorLocationAndRotation");
		}
		if (EnableEntity)
		{
			CreatureController.Instance.SetEntityEnable((Entity?)(object)summonedEntity.Entity, enable: true, "TsAnimNotifySummonBeginSkill.SetEntityEnable", sync: true);
		}
		UniTaskExtensions.Forget<bool>(component2.BeginSkillAsync(SkillId, new SkillParam
		{
			Target = (Entity?)(object)component.SkillTarget?.Entity,
			Reason = "TsAnimNotifySummonBeginSkill.UseSummonSkill"
		}));
		return true;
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
