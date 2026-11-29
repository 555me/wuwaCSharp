using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CSharpScript.Game.Utils;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateKeepRelativeLocation.TsAnimNotifyStateKeepRelativeLocation_C")]
public class TsAnimNotifyStateKeepRelativeLocation : TsAnimNotifyStateBase, IStaticVariableResetter, IUnrealUObject, IUnrealObject
{
	private const int DEBUG_SPHERE_RADIUS = 30;

	private const int DEBUG_SPHERE_SEGMENTS = 10;

	private const float MODEL_BUFFER_INTERVAL = 0.1f;

	private static bool IsInit;

	private static Dictionary<AActor, float>? CacheMap;

	[StaticVariableRuleIgnore]
	private static readonly Vector TmpVector1;

	[StaticVariableRuleIgnore]
	private static readonly Vector TmpVector2;

	[StaticVariableRuleIgnore]
	private static readonly Vector TmpVector3;

	[StaticVariableRuleIgnore]
	private static readonly Quat TmpQuat;

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateKeepRelativeLocation.TsAnimNotifyStateKeepRelativeLocation_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_RelativeSocketEnable;

	private static int __PropertyOffset_RelativeSocketName;

	private static int __PropertyOffset_RelativeOffset;

	private static int __PropertyOffset_KeepDuration;

	private static int __PropertyOffset_MaxSpeed;

	private static int __PropertyOffset_ChaseTimeConstant;

	private static int __PropertyOffset_DebugDraw;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool RelativeSocketEnable
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_RelativeSocketEnable);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_RelativeSocketEnable) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe FName RelativeSocketName
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_RelativeSocketName));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_RelativeSocketName), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe FVector RelativeOffset
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_RelativeOffset));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_RelativeOffset), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float KeepDuration
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_KeepDuration);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_KeepDuration) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float MaxSpeed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxSpeed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxSpeed) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float ChaseTimeConstant
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ChaseTimeConstant);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ChaseTimeConstant) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool DebugDraw
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DebugDraw);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DebugDraw) = value;
		}
	}

	static TsAnimNotifyStateKeepRelativeLocation()
	{
		TmpVector1 = Vector.Create();
		TmpVector2 = Vector.Create();
		TmpVector3 = Vector.Create();
		TmpQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		IsInit = false;
		CacheMap = new Dictionary<AActor, float>();
	}

	public static void ResetStaticDefaultValue()
	{
		IsInit = false;
		CacheMap = null;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public override bool K2_NotifyBegin(USkeletalMeshComponent meshComp, UAnimSequenceBase animation, float totalDuration)
	{
		AActor owner = ((UActorComponent)meshComp).GetOwner();
		if (!(owner is TsBaseCharacter))
		{
			return false;
		}
		CharacterActorComponent characterActorComponent = (owner as TsBaseCharacter).CharacterActorComponent;
		if (characterActorComponent == null || !((EntityComponent)characterActorComponent).Valid || characterActorComponent == null || !characterActorComponent.IsAutonomousProxy)
		{
			return false;
		}
		EntityHandle? entityHandle = ((EntityComponent)characterActorComponent).Entity.GetComponent<BaseGroupAiComponent>()?.GetEcologyAttachTarget();
		WorldEntity worldEntity = entityHandle?.Entity;
		if (entityHandle == null || !entityHandle.Valid || worldEntity == null || !((ObjectBase)worldEntity).Valid)
		{
			return false;
		}
		CharacterActorComponent component = ((Entity)worldEntity).GetComponent<CharacterActorComponent>();
		if (component == null || !((EntityComponent)component).Valid)
		{
			return false;
		}
		Initialize();
		float val = KeepDuration / 1000f;
		float value = ((KeepDuration > 0f) ? Math.Min(totalDuration, val) : totalDuration);
		CacheMap.Add(owner, value);
		return true;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public override bool K2_NotifyTick(USkeletalMeshComponent meshComp, UAnimSequenceBase animation, float frameDeltaTime)
	{
		AActor owner = ((UActorComponent)meshComp).GetOwner();
		if (!(owner is TsBaseCharacter))
		{
			return false;
		}
		CharacterActorComponent characterActorComponent = (owner as TsBaseCharacter).CharacterActorComponent;
		if (characterActorComponent == null || !((EntityComponent)characterActorComponent).Valid || !characterActorComponent.IsAutonomousProxy)
		{
			return false;
		}
		Dictionary<AActor, float>? cacheMap = CacheMap;
		if (cacheMap == null || !cacheMap.TryGetValue(owner, out var value))
		{
			return false;
		}
		EntityHandle? entityHandle = ((EntityComponent)characterActorComponent).Entity.GetComponent<BaseGroupAiComponent>()?.GetEcologyAttachTarget();
		WorldEntity worldEntity = entityHandle?.Entity;
		if (entityHandle == null || !entityHandle.Valid || worldEntity == null || !((ObjectBase)worldEntity).Valid)
		{
			return false;
		}
		CharacterActorComponent component = ((Entity)worldEntity).GetComponent<CharacterActorComponent>();
		if (component == null || !((EntityComponent)component).Valid)
		{
			return false;
		}
		KeepRelativeLocation(characterActorComponent, component, value, frameDeltaTime);
		return true;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public override bool K2_NotifyEnd(USkeletalMeshComponent meshComp, UAnimSequenceBase animation)
	{
		AActor owner = ((UActorComponent)meshComp).GetOwner();
		if (!(owner is TsBaseCharacter))
		{
			return false;
		}
		CacheMap?.Remove(owner);
		return true;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public override string GetNotifyName()
	{
		return "保持相对怪物组Attach目标的相对位置";
	}

	private void KeepRelativeLocation(CharacterActorComponent actorComp, CharacterActorComponent targetActorComp, float totalDuration, float frameDeltaTime)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		Vector targetLocation = GetTargetLocation(targetActorComp);
		Vector val = ComputeSmoothLocation(actorComp, targetLocation, totalDuration, frameDeltaTime);
		CharacterAnimationComponent component = ((EntityComponent)actorComp).Entity.GetComponent<CharacterAnimationComponent>();
		int num;
		Nullable val2;
		if (component != null && ((EntityComponent)component).Valid)
		{
			num = ((frameDeltaTime > 0.1f) ? 1 : 0);
			if (num != 0)
			{
				val2 = component.GetMeshTransform();
				goto IL_0051;
			}
		}
		else
		{
			num = 0;
		}
		val2 = null;
		goto IL_0051;
		IL_0051:
		Nullable val3 = val2;
		actorComp.SetActorLocation(val.ToUeVector(false), "TsAnimNotifyStateKeepRelativeLocation", sweep: false);
		if (num != 0 && val3.HasValue)
		{
			component.SetModelBuffer(val3.Value, frameDeltaTime * 1000f * CharacterModel.Instance.InverseSelfCenteredTimeDilation);
		}
	}

	private Vector ComputeSmoothLocation(CharacterActorComponent actorComp, Vector targetLocation, float totalDuration, float frameDeltaTime)
	{
		Vector tmpVector = TmpVector3;
		targetLocation.Subtraction(actorComp.ActorLocationProxy, tmpVector);
		double num = tmpVector.Size();
		if (num < 0.0001)
		{
			return targetLocation;
		}
		float num2 = totalDuration - ((UAnimNotifyState)this).GetCurrentTimeLength();
		bool num3 = num2 > frameDeltaTime && (double)num2 > 0.0001;
		float num4 = 0f;
		if (num3)
		{
			num4 = (float)(num * (double)(frameDeltaTime / num2));
		}
		else if ((double)ChaseTimeConstant > 0.0001)
		{
			num4 = (float)(num * (1.0 - Math.Exp((0f - frameDeltaTime) / ChaseTimeConstant)));
		}
		else
		{
			num4 = ((MaxSpeed > 0f) ? (MaxSpeed * frameDeltaTime) : ((float)num));
		}
		if (MaxSpeed > 0f)
		{
			float num5 = MaxSpeed * frameDeltaTime;
			if (num4 > num5)
			{
				num4 = num5;
			}
		}
		if ((double)num4 >= num)
		{
			return targetLocation;
		}
		tmpVector.MultiplyEqual((double)num4 / num);
		tmpVector.AdditionEqual(actorComp.ActorLocationProxy);
		return tmpVector;
	}

	private Vector GetTargetLocation(CharacterActorComponent targetActorComp)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		Vector tmpVector = TmpVector1;
		Vector tmpVector2 = TmpVector2;
		if (RelativeSocketEnable && RelativeSocketName != FName.op_Implicit((string)null) && !StringUtils.IsNothing(((object)RelativeSocketName/*cast due to constrained. prefix*/).ToString()))
		{
			FVectorDouble socketLocation = targetActorComp.GetSocketLocation(RelativeSocketName);
			tmpVector.DeepCopy(ref socketLocation);
		}
		else
		{
			tmpVector.DeepCopy(targetActorComp.ActorLocationProxy);
		}
		if (DebugDraw)
		{
			DrawDebugSphere(tmpVector, ColorUtils.LinearRed);
		}
		_ = RelativeOffset;
		FVector relativeOffset = RelativeOffset;
		tmpVector2.FromUeVector(ref relativeOffset);
		Quat tmpQuat = TmpQuat;
		targetActorComp.ActorRotationProxy.Quaternion(tmpQuat);
		tmpQuat.RotateVector(tmpVector2, tmpVector2);
		tmpVector.AdditionEqual(tmpVector2);
		if (DebugDraw)
		{
			DrawDebugSphere(tmpVector, ColorUtils.LinearGreen);
		}
		return tmpVector;
	}

	private static void DrawDebugSphere(Vector location, FLinearColor color)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)GlobalData.World, location.ToUeVector(false), 30f, 10, (Nullable)color, 0f, 0f);
	}

	private static void Initialize()
	{
		if (!IsInit)
		{
			CacheMap = new Dictionary<AActor, float>();
			IsInit = true;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateKeepRelativeLocation.TsAnimNotifyStateKeepRelativeLocation_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsAnimNotifyStateKeepRelativeLocation()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsAnimNotifyStateKeepRelativeLocation(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsAnimNotifyStateKeepRelativeLocation(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe virtual void __CPPCALL_K2_NotifyBegin_Implementation(__K2_NotifyBegin_FunctionParams* __Params)
	{
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__K2_NotifyBegin_FunctionParams)__Params).MeshComp);
		UAnimSequenceBase orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimSequenceBase>(((__K2_NotifyBegin_FunctionParams)__Params).Animation);
		((__K2_NotifyBegin_FunctionParams)__Params).__Result = ((UKuroAnimNotifyState)this).K2_NotifyBegin(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2, ((__K2_NotifyBegin_FunctionParams)__Params).TotalDuration);
	}

	protected unsafe virtual void __CPPCALL_K2_NotifyTick_Implementation(__K2_NotifyTick_FunctionParams* __Params)
	{
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__K2_NotifyTick_FunctionParams)__Params).MeshComp);
		UAnimSequenceBase orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimSequenceBase>(((__K2_NotifyTick_FunctionParams)__Params).Animation);
		((__K2_NotifyTick_FunctionParams)__Params).__Result = ((UKuroAnimNotifyState)this).K2_NotifyTick(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2, ((__K2_NotifyTick_FunctionParams)__Params).FrameDeltaTime);
	}

	protected unsafe virtual void __CPPCALL_K2_NotifyEnd_Implementation(__K2_NotifyEnd_FunctionParams* __Params)
	{
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__K2_NotifyEnd_FunctionParams)__Params).MeshComp);
		UAnimSequenceBase orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimSequenceBase>(((__K2_NotifyEnd_FunctionParams)__Params).Animation);
		((__K2_NotifyEnd_FunctionParams)__Params).__Result = ((UKuroAnimNotifyState)this).K2_NotifyEnd(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2);
	}

	protected unsafe virtual void __CPPCALL_GetNotifyName_Implementation(__GetNotifyName_FunctionParams* __Params)
	{
		FString.CopyFrom((void*)(&((__GetNotifyName_FunctionParams)__Params).__Result), ((UAnimNotifyState)this).GetNotifyName());
	}
}
