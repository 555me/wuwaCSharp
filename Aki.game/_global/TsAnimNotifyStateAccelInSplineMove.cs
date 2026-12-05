using System;
using System.Collections.Generic;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateAccelInSplineMove.TsAnimNotifyStateAccelInSplineMove_C")]
public class TsAnimNotifyStateAccelInSplineMove : TsAnimNotifyStateBase, IUnrealUObject, IUnrealObject
{
	[StaticVariableRuleIgnore]
	private static Vector? CurrentSpeed;

	[StaticVariableRuleIgnore]
	private static Vector? TmpVector;

	private Dictionary<AActor, Vector>? AddSpeedMap;

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateAccelInSplineMove.TsAnimNotifyStateAccelInSplineMove_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override bool K2_NotifyTick(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation, float frameDeltaTime)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAnimNotifyStateAccelInSplineMove) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_NotifyTick"), StaticClass(), ref num, ref num2))
		{
			return K2_NotifyTick_Implementation(meshComp, animation, frameDeltaTime);
		}
		__K2_NotifyTick_FunctionParams* ptr = (__K2_NotifyTick_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__K2_NotifyTick_FunctionParams)ptr).MeshComp = ((meshComp != null) ? ((UnrealObject)meshComp).NativePtr : 0);
		((__K2_NotifyTick_FunctionParams)ptr).Animation = ((animation != null) ? ((UnrealObject)animation).NativePtr : 0);
		((__K2_NotifyTick_FunctionParams)ptr).FrameDeltaTime = frameDeltaTime;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		bool _Result = ((__K2_NotifyTick_FunctionParams)ptr).__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected virtual bool K2_NotifyTick_Implementation(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation, float frameDeltaTime)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		AActor owner = ((UActorComponent)meshComp).GetOwner();
		if (!(owner is TsBaseCharacter))
		{
			return false;
		}
		Entity entityNoBlueprint = (owner as TsBaseCharacter).GetEntityNoBlueprint();
		if (entityNoBlueprint == null || !((ObjectBase)entityNoBlueprint).Valid)
		{
			return false;
		}
		CharacterSplineMoveComponent component = entityNoBlueprint.GetComponent<CharacterSplineMoveComponent>();
		if (component == null || !((EntityComponent)component).Active)
		{
			return false;
		}
		if ((int)component.CurrentSplineMoveType != 0)
		{
			return false;
		}
		CharacterActorComponent characterActorComponent = (owner as TsBaseCharacter).CharacterActorComponent;
		if (!(EntityComponent)(object)characterActorComponent)
		{
			return false;
		}
		Initialize();
		InitializeSelf();
		CharacterAnimationComponent component2 = ((EntityComponent)characterActorComponent).Entity.GetComponent<CharacterAnimationComponent>();
		if (component2 != null && component2.HasKuroRootMotion)
		{
			CharacterMoveComponent component3 = ((EntityComponent)characterActorComponent).Entity.GetComponent<CharacterMoveComponent>();
			if (!(EntityComponent)(object)component3)
			{
				return false;
			}
			Vector val = (AddSpeedMap.TryGetValue(owner, out Vector value) ? value : null);
			if (val == null)
			{
				val = Vector.Create(0.0, 0.0, 0.0);
				AddSpeedMap.Add(owner, val);
			}
			CurrentSpeed.DeepCopy(val);
			if (!CalculateNewSpeed(val, characterActorComponent, frameDeltaTime, owner as TsBaseCharacter))
			{
				return false;
			}
			CurrentSpeed.Addition(val, TmpVector);
			TmpVector.MultiplyEqual((double)(frameDeltaTime / 2f));
			component3.MoveCharacter(TmpVector, frameDeltaTime, "ANSAccelInSplineMove");
			characterActorComponent.ActorVelocityProxy.Addition(val, TmpVector);
			((UMovementComponent)((ACharacter)(owner as TsBaseCharacter)).CharacterMovement).Velocity = TmpVector.ToUeVectorOld();
			((EntityComponent)characterActorComponent).Entity.GetComponent<UeMovementTickManageComponent>()?.CacheVelocityInfo("SetActorVelocity");
			return true;
		}
		AddSpeedMap.Remove(owner);
		Vector? currentSpeed = CurrentSpeed;
		FVector velocity = ((UMovementComponent)((ACharacter)(owner as TsBaseCharacter)).CharacterMovement).Velocity;
		currentSpeed.FromUeVector(ref velocity);
		if (!CalculateNewSpeed(CurrentSpeed, characterActorComponent, frameDeltaTime, owner as TsBaseCharacter))
		{
			return false;
		}
		((UMovementComponent)((ACharacter)(owner as TsBaseCharacter)).CharacterMovement).Velocity = CurrentSpeed.ToUeVectorOld();
		((EntityComponent)characterActorComponent).Entity.GetComponent<UeMovementTickManageComponent>()?.CacheVelocityInfo("SetActorVelocity");
		return true;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override bool K2_NotifyEnd(USkeletalMeshComponent meshComp, UAnimSequenceBase animation)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAnimNotifyStateAccelInSplineMove) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_NotifyEnd"), StaticClass(), ref num, ref num2))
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

	protected virtual bool K2_NotifyEnd_Implementation(USkeletalMeshComponent meshComp, UAnimSequenceBase animation)
	{
		AActor owner = ((UActorComponent)meshComp).GetOwner();
		if (owner != null)
		{
			AddSpeedMap?.Remove(owner);
		}
		return true;
	}

	private bool CalculateNewSpeed(Vector inOutSpeed, CharacterActorComponent actorComp, float frameDeltaTime, TsBaseCharacter owner)
	{
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		if (actorComp.InputDirectProxy.IsNearlyZero(9.999999747378752E-05))
		{
			double num = inOutSpeed.SizeSquared2D();
			if (num > 1E-08)
			{
				double num2 = Math.Sqrt(num);
				double num3 = Math.Max(0.0, num2 - (double)(CharacterSplineMoveComponent.SplineMoveConfig.AnsAccel * frameDeltaTime)) / num2;
				inOutSpeed.X *= num3;
				inOutSpeed.Y *= num3;
			}
			return true;
		}
		actorComp.InputDirectProxy.Multiply((double)(CharacterSplineMoveComponent.SplineMoveConfig.AnsAccel * frameDeltaTime), TmpVector);
		inOutSpeed.AdditionEqual(TmpVector);
		double num4 = MathUtils.Instance.Square((double)CharacterSplineMoveComponent.SplineMoveConfig.MaxFlySpeed);
		double num5 = inOutSpeed.SizeSquared2D();
		if (num5 > num4)
		{
			double num6 = Math.Sqrt(num4 / num5);
			inOutSpeed.X *= num6;
			inOutSpeed.Y *= num6;
		}
		if (inOutSpeed.ContainsNaN())
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("target", inOutSpeed);
			buffer[1] = ("OwnerVelocity", ((UMovementComponent)((ACharacter)owner).CharacterMovement).Velocity);
			buffer[2] = ("newSizeSquared", num5);
			buffer[3] = ("maxSpeedSquared", num4);
			instance.Error((ELogModule)83, (ELogAuthor)6, "TsAnimNotifyStateAccelInSplineMove Nan Speed", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		return true;
	}

	private static void Initialize()
	{
		if (CurrentSpeed == null)
		{
			CurrentSpeed = Vector.Create();
			TmpVector = Vector.Create();
		}
	}

	private void InitializeSelf()
	{
		if (AddSpeedMap == null)
		{
			AddSpeedMap = new Dictionary<AActor, Vector>();
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateAccelInSplineMove.TsAnimNotifyStateAccelInSplineMove_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsAnimNotifyStateAccelInSplineMove()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsAnimNotifyStateAccelInSplineMove(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsAnimNotifyStateAccelInSplineMove(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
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
}
