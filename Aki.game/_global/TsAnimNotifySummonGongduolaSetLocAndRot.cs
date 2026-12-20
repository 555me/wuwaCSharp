using System;
using CSharpScript.Game.LevelGamePlay.GongduolaSummon;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AnimNotify/TsAnimNotifySummonGongduolaSetLocAndRot.TsAnimNotifySummonGongduolaSetLocAndRot_C")]
public class TsAnimNotifySummonGongduolaSetLocAndRot : TsAnimNotifyBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AnimNotify/TsAnimNotifySummonGongduolaSetLocAndRot.TsAnimNotifySummonGongduolaSetLocAndRot_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override bool K2_Notify(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAnimNotifySummonGongduolaSetLocAndRot) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_Notify"), StaticClass(), ref num, ref num2))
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
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Expected Obj, but got Unknown
		AActor owner = ((UActorComponent)meshComp).GetOwner();
		Vector newLoc = GongduolaSummonModel.Instance?.SummonLocation;
		Rotator newRot = GongduolaSummonModel.Instance?.SummonRotation;
		Vector val = GongduolaSummonModel.Instance?.SummonGravityDir;
		TsBaseVehicle tsBaseVehicle = owner as TsBaseVehicle;
		if (tsBaseVehicle != null && newLoc != null && newRot != null && val != null)
		{
			Entity entity = ((EntityComponent)tsBaseVehicle.VehicleActorComponent).Entity;
			VehicleMoveComponent component = entity.GetComponent<VehicleMoveComponent>();
			if (component == null || !((EntityComponent)component).Valid)
			{
				Log instance = Log.Instance;
				(string, object) reference = ("EntityId", ((ObjectBase)(entity?)).Id);
				instance.Error((ELogModule)4, (ELogAuthor)32, "[TsAnimNotifySummonGongduolaSetLocAndRot] moveComp is invalid", new ReadOnlySpan<(string, object)>(in reference));
				return false;
			}
			CreatureController.Instance.SetEntityEnable(entity, enable: false, "GongduolaSummonController.AfterPlayCancelSummonAnim");
			GongduolaSummonController.Instance.StopCancelSummonAnim(entity);
			if (!val.IsZero())
			{
				entity.GetComponent<VehicleGravityComponent>()?.SetGravityByPriority(0, (IVector)(object)val);
			}
			TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				//IL_0012: Unknown result type (might be due to invalid IL or missing references)
				//IL_001d: Unknown result type (might be due to invalid IL or missing references)
				tsBaseVehicle.VehicleActorComponent.SetActorLocationAndRotation(newLoc.ToUeVector(false), newRot.ToUeRotator(), "TsAnimNotifySummonGongduolaSetLocAndRot");
				CreatureController.Instance.SetEntityEnable(((EntityComponent)tsBaseVehicle.VehicleActorComponent).Entity, enable: true, "GongduolaSummonController.BeforePlaySummonAnim");
				GongduolaSummonModel.Instance.SummonLocation = null;
				GongduolaSummonModel.Instance.SummonRotation = null;
				GongduolaSummonController.Instance.PlaySummonAnim(entity);
				Log.Instance.Info((ELogModule)4, (ELogAuthor)32, "[ChTest]TsAnimNotifySummonGongduolaSetLocAndRot", default(ReadOnlySpan<(string, object)>));
			}), 500f, (Stat)null, (string)null, true, 1f);
		}
		return true;
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AnimNotify/TsAnimNotifySummonGongduolaSetLocAndRot.TsAnimNotifySummonGongduolaSetLocAndRot_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsAnimNotifySummonGongduolaSetLocAndRot()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsAnimNotifySummonGongduolaSetLocAndRot(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsAnimNotifySummonGongduolaSetLocAndRot(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe virtual void __CPPCALL_K2_Notify_Implementation(__K2_Notify_FunctionParams* __Params)
	{
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__K2_Notify_FunctionParams)__Params).MeshComp);
		UAnimSequenceBase orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimSequenceBase>(((__K2_Notify_FunctionParams)__Params).Animation);
		((__K2_Notify_FunctionParams)__Params).__Result = K2_Notify_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2);
	}
}
