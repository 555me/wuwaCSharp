using System;
using System.Runtime.CompilerServices;
using CSharpScript.Game.Camera;
using CSharpScript.Game.NewWorld.Character.Common.Component.Explore;
using CSharpScript.Game.NewWorld.Vehicle.Common;
using Cysharp.Threading.Tasks;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AnimNotify/TsAnimNotifyVehicleCatapultToTarget.TsAnimNotifyVehicleCatapultToTarget_C")]
public class TsAnimNotifyVehicleCatapultToTarget : TsAnimNotifyBase, IUnrealUObject, IUnrealObject
{
	[StaticVariableRuleIgnore]
	private static readonly Vector TmpPos = Vector.Create();

	[StaticVariableRuleIgnore]
	private static readonly Vector TmpOffset = Vector.Create();

	private const float DEBUG_SPHERE_RADIUS = 50f;

	private const int DEBUG_SPHERE_SEGMENTS = 12;

	private const float DEBUG_SPHERE_DURATION = 3f;

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AnimNotify/TsAnimNotifyVehicleCatapultToTarget.TsAnimNotifyVehicleCatapultToTarget_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_LocationOffset;

	private static int __PropertyOffset_HeightOffset;

	private static int __PropertyOffset_NoTargetCameraDistance;

	private static int __PropertyOffset_NoTargetTraceRadius;

	private static int __PropertyOffset_GravityMagnitude;

	private static int __PropertyOffset_Debug;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe FVector LocationOffset
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_LocationOffset));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_LocationOffset), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float HeightOffset
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_HeightOffset);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_HeightOffset) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float NoTargetCameraDistance
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_NoTargetCameraDistance);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_NoTargetCameraDistance) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float NoTargetTraceRadius
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_NoTargetTraceRadius);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_NoTargetTraceRadius) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float GravityMagnitude
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_GravityMagnitude);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_GravityMagnitude) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool Debug
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Debug);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Debug) = value;
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public override bool K2_Notify(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation)
	{
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		if (!(((UActorComponent)meshComp).GetOwner() is TsBaseVehicle tsBaseVehicle))
		{
			return false;
		}
		Entity entityNoBlueprint = tsBaseVehicle.GetEntityNoBlueprint();
		if (entityNoBlueprint == null)
		{
			return false;
		}
		VehicleActionComponent component = entityNoBlueprint.GetComponent<VehicleActionComponent>();
		if (component == null)
		{
			return false;
		}
		MotorcycleExploreComponent component2 = entityNoBlueprint.GetComponent<MotorcycleExploreComponent>();
		bool flag = !Debug && false;
		Vector tmpPos = TmpPos;
		Vector val = component2?.GetInteractingTargetLocation();
		if (val != null)
		{
			tmpPos.DeepCopy(val);
		}
		else
		{
			VehicleActorComponent component3 = entityNoBlueprint.GetComponent<VehicleActorComponent>();
			if (component3 == null)
			{
				return false;
			}
			Vector cameraForward = CameraController.Instance.MainModel.FightCamera.LogicComponent.CameraForward;
			Vector actorLocationProxy = component3.ActorLocationProxy;
			tmpPos.DeepCopy(actorLocationProxy);
			tmpPos.X += cameraForward.X * (double)NoTargetCameraDistance;
			tmpPos.Y += cameraForward.Y * (double)NoTargetCameraDistance;
			tmpPos.Z += cameraForward.Z * (double)NoTargetCameraDistance;
			UTraceSphereElement traceTypeElement = TraceElementModel.Instance.GetTraceTypeElement<UTraceSphereElement>(KuroTraceTypeQuery.Visible, (UObject)(object)GlobalData.World, true, true);
			traceTypeElement.Radius = NoTargetTraceRadius;
			((UTraceBaseElement)traceTypeElement).ActorsToIgnore.Empty(true);
			if (flag)
			{
				((UTraceBaseElement)traceTypeElement).SetDrawDebugTrace((EDrawDebugTrace)2);
			}
			TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)traceTypeElement, (IVector)(object)actorLocationProxy);
			TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)traceTypeElement, (IVector)(object)tmpPos);
			if (TraceElementCommon.Instance.SphereTrace(traceTypeElement, "VehicleCatapultToTarget") && ((UTraceBaseElement)traceTypeElement).HitResult.bBlockingHit)
			{
				TraceElementCommon.Instance.GetHitLocation(((UTraceBaseElement)traceTypeElement).HitResult, 0, (IVector)(object)tmpPos);
			}
		}
		if (flag)
		{
			FLinearColor value = ((val != null) ? new FLinearColor(0f, 1f, 0f, 1f) : new FLinearColor(1f, 0f, 0f, 1f));
			UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)GlobalData.World, tmpPos.ToUeVector(false), 50f, 12, (Nullable)value, 3f, 0f);
			VehicleCatapultComponent component4 = entityNoBlueprint.GetComponent<VehicleCatapultComponent>();
			if (component4 != null)
			{
				component4.DebugDraw = true;
			}
		}
		Vector tmpOffset = TmpOffset;
		FVector locationOffset = LocationOffset;
		tmpOffset.FromUeVector(ref locationOffset);
		UniTaskExtensions.Forget<bool>(component.StartCatapultToTarget(tmpPos, tmpOffset, HeightOffset, GravityMagnitude, val != null));
		return true;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public override string GetNotifyName()
	{
		return "载具弹射到目标";
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AnimNotify/TsAnimNotifyVehicleCatapultToTarget.TsAnimNotifyVehicleCatapultToTarget_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsAnimNotifyVehicleCatapultToTarget()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsAnimNotifyVehicleCatapultToTarget(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsAnimNotifyVehicleCatapultToTarget(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe virtual void __CPPCALL_K2_Notify_Implementation(__K2_Notify_FunctionParams* __Params)
	{
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__K2_Notify_FunctionParams)__Params).MeshComp);
		UAnimSequenceBase orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimSequenceBase>(((__K2_Notify_FunctionParams)__Params).Animation);
		((__K2_Notify_FunctionParams)__Params).__Result = ((UKuroAnimNotify)this).K2_Notify(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2);
	}

	protected unsafe virtual void __CPPCALL_GetNotifyName_Implementation(__GetNotifyName_FunctionParams* __Params)
	{
		FString.CopyFrom((void*)(&((__GetNotifyName_FunctionParams)__Params).__Result), ((UAnimNotify)this).GetNotifyName());
	}
}
