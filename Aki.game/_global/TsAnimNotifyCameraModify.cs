using System;
using System.Runtime.CompilerServices;
using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using CSharpScript.Game.Camera;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AnimNotify/TsAnimNotifyCameraModify.TsAnimNotifyCameraModify_C")]
public class TsAnimNotifyCameraModify : TsAnimNotifyBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AnimNotify/TsAnimNotifyCameraModify.TsAnimNotifyCameraModify_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_Tag;

	private static int __PropertyOffset_持续时间;

	private static int __PropertyOffset_淡入时间;

	private static int __PropertyOffset_淡出时间;

	private static int __PropertyOffset_淡入曲线;

	private SBaseCurve? _淡入曲线;

	private static int __PropertyOffset_淡出曲线;

	private SBaseCurve? _淡出曲线;

	private static int __PropertyOffset_打断淡出时间;

	private static int __PropertyOffset_相机修改配置;

	private SCameraModifier_Settings? _相机修改配置;

	private static int __PropertyOffset_生效客户端类型;

	private static int __PropertyOffset_CameraAttachSocket;

	private static int __PropertyOffset_条件;

	private TArray<SCameraModifier_Condition>? _条件;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe FGameplayTag Tag
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FGameplayTag>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Tag));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Tag), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float 持续时间
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_持续时间);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_持续时间) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float 淡入时间
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_淡入时间);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_淡入时间) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float 淡出时间
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_淡出时间);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_淡出时间) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public SBaseCurve 淡入曲线
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _淡入曲线 ?? (_淡入曲线 = new SBaseCurve(((UnrealObject)this).NativePtr + __PropertyOffset_淡入曲线, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SBaseCurve.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_淡入曲线, (value != null) ? ((UnrealObject)value).NativePtr : 0, 1, false);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public SBaseCurve 淡出曲线
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _淡出曲线 ?? (_淡出曲线 = new SBaseCurve(((UnrealObject)this).NativePtr + __PropertyOffset_淡出曲线, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SBaseCurve.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_淡出曲线, (value != null) ? ((UnrealObject)value).NativePtr : 0, 1, false);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float 打断淡出时间
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_打断淡出时间);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_打断淡出时间) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public SCameraModifier_Settings 相机修改配置
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _相机修改配置 ?? (_相机修改配置 = new SCameraModifier_Settings(((UnrealObject)this).NativePtr + __PropertyOffset_相机修改配置, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SCameraModifier_Settings.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_相机修改配置, (value != null) ? ((UnrealObject)value).NativePtr : 0, 1, false);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe ECameraAnsEffectiveClientType 生效客户端类型
	{
		get
		{
			return *(ECameraAnsEffectiveClientType*)(((UnrealObject)this).NativePtr + __PropertyOffset_生效客户端类型);
		}
		set
		{
			*(ECameraAnsEffectiveClientType*)(((UnrealObject)this).NativePtr + __PropertyOffset_生效客户端类型) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string CameraAttachSocket
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraAttachSocket));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraAttachSocket), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TArray<SCameraModifier_Condition> 条件
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _条件 ?? (_条件 = new TArray<SCameraModifier_Condition>(((UnrealObject)this).NativePtr + __PropertyOffset_条件, (UnrealObject)(object)this));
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
		if (((object)this).GetType() == typeof(TsAnimNotifyCameraModify) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_Notify"), StaticClass(), ref num, ref num2))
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
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		AActor owner = ((UActorComponent)meshComp).GetOwner();
		if (owner == null)
		{
			return false;
		}
		TsBaseCharacter tsBaseCharacter = owner as TsBaseCharacter;
		TsBaseVehicle tsBaseVehicle = owner as TsBaseVehicle;
		if (tsBaseCharacter == null && tsBaseVehicle == null)
		{
			return false;
		}
		EntityHandle entityById = CreatureModel.Instance.GetEntityById(tsBaseCharacter?.EntityId ?? tsBaseVehicle.EntityId);
		if (entityById == null || !entityById.Valid)
		{
			return false;
		}
		if (!CharacterUtils.CanCharacterMonsterOrSummonedDisplayEffect(entityById))
		{
			return false;
		}
		FightCameraLogicComponent logicComponent = CameraController.Instance.MainModel.FightCamera.LogicComponent;
		if (logicComponent == null || !((EntityComponent)logicComponent).Valid)
		{
			return false;
		}
		UAnimMontage anim = null;
		UAnimMontage val = (UAnimMontage)(object)((animation is UAnimMontage) ? animation : null);
		if (val != null)
		{
			anim = val;
		}
		if (CameraUtility.CheckApplyCameraModifyCondition(entityById, 相机修改配置, 生效客户端类型, 条件))
		{
			AActor val2 = null;
			if (生效客户端类型 != ECameraAnsEffectiveClientType.单客户端_角色为中心_ && 生效客户端类型 != ECameraAnsEffectiveClientType.全客户端_角色为中心_ && 生效客户端类型 != ECameraAnsEffectiveClientType.锁定目标客户端_角色为中心_ && 生效客户端类型 != ECameraAnsEffectiveClientType.仇恨目标客户端_角色为中心_ && 生效客户端类型 != ECameraAnsEffectiveClientType.单客户端_载具为中心_ && 生效客户端类型 != ECameraAnsEffectiveClientType.全客户端_载具为中心_)
			{
				val2 = owner;
				if (生效客户端类型 != ECameraAnsEffectiveClientType.单客户端_声骸为中心_ && 生效客户端类型 != ECameraAnsEffectiveClientType.全客户端_声骸为中心_ && 生效客户端类型 != ECameraAnsEffectiveClientType.单客户端_伴生物为中心_ && 生效客户端类型 != ECameraAnsEffectiveClientType.全客户端_伴生物为中心_)
				{
					相机修改配置.IsLockInput = true;
					相机修改配置.OverrideCameraInput = true;
				}
			}
			OneOf<TsBaseCharacter, TsBaseVehicle> newLookAtActor = default;
			if (val2 is TsBaseCharacter tsBaseCharacter2)
			{
				newLookAtActor = OneOf<TsBaseCharacter, TsBaseVehicle>.op_Implicit(tsBaseCharacter2);
			}
			else if (val2 is TsBaseVehicle tsBaseVehicle2)
			{
				newLookAtActor = OneOf<TsBaseCharacter, TsBaseVehicle>.op_Implicit(tsBaseVehicle2);
			}
			OneOf<TsBaseCharacter, TsBaseVehicle> animOwner = default;
			if (owner is TsBaseCharacter tsBaseCharacter3)
			{
				animOwner = OneOf<TsBaseCharacter, TsBaseVehicle>.op_Implicit(tsBaseCharacter3);
			}
			else if (owner is TsBaseVehicle tsBaseVehicle3)
			{
				animOwner = OneOf<TsBaseCharacter, TsBaseVehicle>.op_Implicit(tsBaseVehicle3);
			}
			logicComponent.ApplyCameraModify(Tag, 持续时间, 淡入时间, 淡出时间, 相机修改配置, (UAnimSequenceBase?)(object)anim, 打断淡出时间, 淡入曲线, 淡出曲线, newLookAtActor, CameraAttachSocket, animOwner);
		}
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
		if (((object)this).GetType() == typeof(TsAnimNotifyCameraModify) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("GetNotifyName"), StaticClass(), ref num, ref num2))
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
		return "Modify镜头";
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AnimNotify/TsAnimNotifyCameraModify.TsAnimNotifyCameraModify_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsAnimNotifyCameraModify()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsAnimNotifyCameraModify(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsAnimNotifyCameraModify(nint NativeObjectPtr)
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
