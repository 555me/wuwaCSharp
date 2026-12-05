using System;
using System.Runtime.CompilerServices;
using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using CSharpScript.Game.Camera;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateCameraModify.TsAnimNotifyStateCameraModify_C")]
public class TsAnimNotifyStateCameraModify : TsAnimNotifyStateBase, IUnrealUObject, IUnrealObject
{
	private const int MODIFY_TIME_LENGTH = 100;

	private int ModifyInstance;

	private bool IsStopByCharacterType;

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateCameraModify.TsAnimNotifyStateCameraModify_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_Tag;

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

	private static int __PropertyOffset_打断后继续;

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
		set
		{
			TArrayExtensions.CopyAssign<SCameraModifier_Condition>(条件, value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool 打断后继续
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_打断后继续);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_打断后继续) = value;
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override bool K2_NotifyBegin(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation, float totalDuration)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAnimNotifyStateCameraModify) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_NotifyBegin"), StaticClass(), ref num, ref num2))
		{
			return K2_NotifyBegin_Implementation(meshComp, animation, totalDuration);
		}
		__K2_NotifyBegin_FunctionParams* ptr = (__K2_NotifyBegin_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__K2_NotifyBegin_FunctionParams)ptr).MeshComp = ((meshComp != null) ? ((UnrealObject)meshComp).NativePtr : 0);
		((__K2_NotifyBegin_FunctionParams)ptr).Animation = ((animation != null) ? ((UnrealObject)animation).NativePtr : 0);
		((__K2_NotifyBegin_FunctionParams)ptr).TotalDuration = totalDuration;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		bool _Result = ((__K2_NotifyBegin_FunctionParams)ptr).__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected virtual bool K2_NotifyBegin_Implementation(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation, float totalDuration)
	{
		AActor owner = ((UActorComponent)meshComp).GetOwner();
		if (!(owner is TsBaseCharacter) && !(owner is TsBaseVehicle))
		{
			return false;
		}
		FightCameraLogicComponent? fightCameraLogicComponent = CameraController.Instance.MainModel.FightCamera?.LogicComponent;
		if (fightCameraLogicComponent == null || !((EntityComponent)fightCameraLogicComponent).Valid)
		{
			return false;
		}
		EntityHandle entityById = CreatureModel.Instance.GetEntityById((owner as TsBaseCharacter).EntityId);
		if (entityById == null || !entityById.Valid)
		{
			return false;
		}
		IsStopByCharacterType = !CharacterUtils.CanCharacterMonsterOrSummonedDisplayEffect(entityById);
		if (IsStopByCharacterType)
		{
			return false;
		}
		return CheckAndPlayCameraModify(meshComp, animation, entityById);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override bool K2_NotifyTick(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation, float deltaTime)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAnimNotifyStateCameraModify) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_NotifyTick"), StaticClass(), ref num, ref num2))
		{
			return K2_NotifyTick_Implementation(meshComp, animation, deltaTime);
		}
		__K2_NotifyTick_FunctionParams* ptr = (__K2_NotifyTick_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__K2_NotifyTick_FunctionParams)ptr).MeshComp = ((meshComp != null) ? ((UnrealObject)meshComp).NativePtr : 0);
		((__K2_NotifyTick_FunctionParams)ptr).Animation = ((animation != null) ? ((UnrealObject)animation).NativePtr : 0);
		((__K2_NotifyTick_FunctionParams)ptr).FrameDeltaTime = deltaTime;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		bool _Result = ((__K2_NotifyTick_FunctionParams)ptr).__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected virtual bool K2_NotifyTick_Implementation(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation, float deltaTime)
	{
		if (!打断后继续)
		{
			return true;
		}
		AActor owner = ((UActorComponent)meshComp).GetOwner();
		TsBaseCharacter tsBaseCharacter = owner as TsBaseCharacter;
		TsBaseVehicle tsBaseVehicle = owner as TsBaseVehicle;
		if (tsBaseCharacter == null && tsBaseVehicle == null)
		{
			return false;
		}
		FightCameraLogicComponent fightCameraLogicComponent = CameraController.Instance.MainModel.FightCamera?.LogicComponent;
		if (fightCameraLogicComponent == null || !((EntityComponent)fightCameraLogicComponent).Valid)
		{
			return false;
		}
		if (fightCameraLogicComponent.HasCameraModify())
		{
			return true;
		}
		EntityHandle entityById = CreatureModel.Instance.GetEntityById(tsBaseCharacter?.EntityId ?? tsBaseVehicle.EntityId);
		if (entityById == null || !entityById.Valid)
		{
			return false;
		}
		if (IsStopByCharacterType)
		{
			return false;
		}
		return CheckAndPlayCameraModify(meshComp, animation, entityById);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override bool K2_NotifyEnd(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAnimNotifyStateCameraModify) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_NotifyEnd"), StaticClass(), ref num, ref num2))
		{
			return K2_NotifyEnd_Implementation(meshComp, animation);
		}
		__K2_NotifyEnd_FunctionParams* ptr = (__K2_NotifyEnd_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__K2_NotifyEnd_FunctionParams)ptr).MeshComp = ((meshComp != null) ? ((UnrealObject)meshComp).NativePtr : 0);
		((__K2_NotifyEnd_FunctionParams)ptr).Animation = ((animation != null) ? ((UnrealObject)animation).NativePtr : 0);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		bool _Result = ((__K2_NotifyEnd_FunctionParams)ptr).__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected virtual bool K2_NotifyEnd_Implementation(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation)
	{
		AActor owner = ((UActorComponent)meshComp).GetOwner();
		if (!(owner is TsBaseCharacter) && !(owner is TsBaseVehicle))
		{
			return false;
		}
		FightCameraLogicComponent fightCameraLogicComponent = CameraController.Instance.MainModel.FightCamera?.LogicComponent;
		if (fightCameraLogicComponent == null || !((EntityComponent)fightCameraLogicComponent).Valid)
		{
			return false;
		}
		fightCameraLogicComponent.StopCameraModify(animation, ModifyInstance);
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
		if (((object)this).GetType() == typeof(TsAnimNotifyStateCameraModify) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("GetNotifyName"), StaticClass(), ref num, ref num2))
		{
			return ((UAnimNotifyState)this).GetNotifyName_Implementation();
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
		return "ModifyANS镜头";
	}

	private bool CheckAndPlayCameraModify(USkeletalMeshComponent meshComp, UAnimSequenceBase animation, EntityHandle entityHandle)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		AActor owner = ((UActorComponent)meshComp).GetOwner();
		if (!(owner is TsBaseCharacter) && !(owner is TsBaseVehicle))
		{
			return false;
		}
		FightCameraLogicComponent fightCameraLogicComponent = CameraController.Instance.MainModel.FightCamera?.LogicComponent;
		if (fightCameraLogicComponent == null || !((EntityComponent)fightCameraLogicComponent).Valid)
		{
			return false;
		}
		if (CameraUtility.CheckApplyCameraModifyCondition(entityHandle, 相机修改配置, 生效客户端类型, 条件))
		{
			OneOf<TsBaseCharacter, TsBaseVehicle> newLookAtActor = default;
			if (生效客户端类型 != ECameraAnsEffectiveClientType.单客户端_角色为中心_ && 生效客户端类型 != ECameraAnsEffectiveClientType.全客户端_角色为中心_ && 生效客户端类型 != ECameraAnsEffectiveClientType.锁定目标客户端_角色为中心_ && 生效客户端类型 != ECameraAnsEffectiveClientType.仇恨目标客户端_角色为中心_ && 生效客户端类型 != ECameraAnsEffectiveClientType.单客户端_载具为中心_ && 生效客户端类型 != ECameraAnsEffectiveClientType.全客户端_载具为中心_)
			{
				newLookAtActor = OneOf<TsBaseCharacter, TsBaseVehicle>.op_Implicit(owner as TsBaseCharacter);
				if (生效客户端类型 != ECameraAnsEffectiveClientType.单客户端_声骸为中心_ && 生效客户端类型 != ECameraAnsEffectiveClientType.全客户端_声骸为中心_ && 生效客户端类型 != ECameraAnsEffectiveClientType.单客户端_伴生物为中心_ && 生效客户端类型 != ECameraAnsEffectiveClientType.全客户端_伴生物为中心_)
				{
					相机修改配置.IsLockInput = true;
					相机修改配置.OverrideCameraInput = true;
				}
			}
			ModifyInstance = fightCameraLogicComponent.ApplyCameraModify(Tag, 100f, 淡入时间, 淡出时间, 相机修改配置, animation, 打断淡出时间, 淡入曲线, 淡出曲线, newLookAtActor, CameraAttachSocket.ToString(), OneOf<TsBaseCharacter, TsBaseVehicle>.op_Implicit(owner as TsBaseCharacter));
		}
		return true;
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateCameraModify.TsAnimNotifyStateCameraModify_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsAnimNotifyStateCameraModify()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsAnimNotifyStateCameraModify(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsAnimNotifyStateCameraModify(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe virtual void __CPPCALL_K2_NotifyBegin_Implementation(__K2_NotifyBegin_FunctionParams* __Params)
	{
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__K2_NotifyBegin_FunctionParams)__Params).MeshComp);
		UAnimSequenceBase orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimSequenceBase>(((__K2_NotifyBegin_FunctionParams)__Params).Animation);
		((__K2_NotifyBegin_FunctionParams)__Params).__Result = K2_NotifyBegin_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2, ((__K2_NotifyBegin_FunctionParams)__Params).TotalDuration);
	}

	protected unsafe virtual void __CPPCALL_K2_NotifyTick_Implementation(__K2_NotifyTick_FunctionParams* __Params)
	{
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__K2_NotifyTick_FunctionParams)__Params).MeshComp);
		UAnimSequenceBase orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimSequenceBase>(((__K2_NotifyTick_FunctionParams)__Params).Animation);
		((__K2_NotifyTick_FunctionParams)__Params).__Result = K2_NotifyTick_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2, ((__K2_NotifyTick_FunctionParams)__Params).FrameDeltaTime);
	}

	protected unsafe virtual void __CPPCALL_K2_NotifyEnd_Implementation(__K2_NotifyEnd_FunctionParams* __Params)
	{
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__K2_NotifyEnd_FunctionParams)__Params).MeshComp);
		UAnimSequenceBase orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimSequenceBase>(((__K2_NotifyEnd_FunctionParams)__Params).Animation);
		((__K2_NotifyEnd_FunctionParams)__Params).__Result = K2_NotifyEnd_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2);
	}

	protected unsafe virtual void __CPPCALL_GetNotifyName_Implementation(__GetNotifyName_FunctionParams* __Params)
	{
		FString.CopyFrom((void*)(&((__GetNotifyName_FunctionParams)__Params).__Result), ((UAnimNotifyState)this).GetNotifyName_Implementation());
	}
}
