using System;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AnimNotify/TsAnimNotifyExecutionAdjust.TsAnimNotifyExecutionAdjust_C")]
public class TsAnimNotifyExecutionAdjust : TsAnimNotifyBase, IStaticVariableResetter, IUnrealUObject, IUnrealObject
{
	private const string PROFILE_KEY = "FightCameraLogicComponent_CheckCollision_ExecutionAdjust";

	private const string AIRWALL_PORFILENAME = "InvisibleWall";

	private static UTraceSphereElement? SphereTrace;

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AnimNotify/TsAnimNotifyExecutionAdjust.TsAnimNotifyExecutionAdjust_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_DetectionRadius;

	private static int __PropertyOffset_CaughtId;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float DetectionRadius
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DetectionRadius);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DetectionRadius) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string CaughtId
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CaughtId));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CaughtId), value);
		}
	}

	static TsAnimNotifyExecutionAdjust()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		SphereTrace = null;
	}

	public static void ResetStaticDefaultValue()
	{
		SphereTrace = null;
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
		if (((object)this).GetType() == typeof(TsAnimNotifyExecutionAdjust) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_Notify"), StaticClass(), ref num, ref num2))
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
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Invalid comparison between Unknown and I4
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		if (!(((UActorComponent)meshComp).GetOwner() is TsBaseCharacter tsBaseCharacter))
		{
			return true;
		}
		CharacterCaughtNewComponent component = ((EntityComponent)tsBaseCharacter.CharacterActorComponent).Entity.GetComponent<CharacterCaughtNewComponent>();
		if (component == null)
		{
			return true;
		}
		if (!component.PendingCaughtList.TryGetValue(CaughtId, out (Entity, long, float) value))
		{
			return true;
		}
		InitTrace();
		Vector val = tsBaseCharacter.CharacterActorComponent?.ActorLocationProxy;
		UTraceSphereElement sphereTrace = SphereTrace;
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)sphereTrace, (IVector)(object)val);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)sphereTrace, (IVector)(object)val);
		sphereTrace.Radius = DetectionRadius;
		if (!TraceElementCommon.Instance.SphereTrace(sphereTrace, "FightCameraLogicComponent_CheckCollision_ExecutionAdjust"))
		{
			return true;
		}
		bool flag = false;
		TArray<int> itemArray = ((UTraceBaseElement)sphereTrace).HitResult.ItemArray;
		for (int i = 0; i < ((UTraceBaseElement)sphereTrace).HitResult.GetHitCount(); i++)
		{
			int num = itemArray.Get(i);
			UKuroHitResult hitResult = ((UTraceBaseElement)sphereTrace).HitResult;
			Nullable val2 = ((hitResult != null) ? new Nullable(hitResult.Components.Get(i)) : ((Nullable)null));
			if (((object)UKuroCollisionLibrary.GetCollisionProfileName(val2.HasValue ? TWeakObjectPtr<UPrimitiveComponent>.op_Implicit(val2.GetValueOrDefault()) : null, num)/*cast due to constrained. prefix*/).ToString().Contains("InvisibleWall"))
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return true;
		}
		CreatureDataComponent component2 = value.Item1.GetComponent<CreatureDataComponent>();
		if (component2 != null && (int)component2.GetEntityType() == 2)
		{
			Vector val3 = Vector.Create((IVector)(object)component2?.GetInitLocation());
			Vector val4 = Vector.Create((IVector)(object)val);
			Vector val5 = Vector.Create();
			val3.Subtraction(val4, val5);
			val5.Normalize(9.99999993922529E-09);
			val5.Multiply((double)DetectionRadius, val5);
			Vector val6 = Vector.Create((IVector)(object)tsBaseCharacter.CharacterActorComponent?.ActorLocation).AdditionEqual(val5);
			tsBaseCharacter.CharacterActorComponent?.SetActorLocation(val6.ToUeVector(false), "ExecutionAdjustMove", sweep: false);
			Vector val7 = Vector.Create((IVector)(object)value.Item1.GetComponent<CharacterActorComponent>()?.ActorLocation).AdditionEqual(val5);
			value.Item1.GetComponent<CharacterActorComponent>()?.SetActorLocation(val7.ToUeVector(false), "ExecutionAdjustMove", sweep: false);
		}
		return true;
	}

	public static void InitTrace()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Expected Obj, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		SphereTrace = new UTraceSphereElement();
		((UTraceBaseElement)SphereTrace).bIsSingle = false;
		((UTraceBaseElement)SphereTrace).bIgnoreSelf = true;
		((UTraceBaseElement)SphereTrace).bTraceComplex = false;
		((UTraceBaseElement)SphereTrace).AddObjectTypeQuery(KuroObjectTypeQuery.WorldStatic);
		((UTraceBaseElement)SphereTrace).AddObjectTypeQuery(KuroObjectTypeQuery.WorldStaticIgnoreBullet);
		((UTraceBaseElement)SphereTrace).WorldContextObject = (UObject)(object)GlobalData.World;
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
		if (((object)this).GetType() == typeof(TsAnimNotifyExecutionAdjust) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("GetNotifyName"), StaticClass(), ref num, ref num2))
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
		return "处决调整位置";
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AnimNotify/TsAnimNotifyExecutionAdjust.TsAnimNotifyExecutionAdjust_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsAnimNotifyExecutionAdjust()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsAnimNotifyExecutionAdjust(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsAnimNotifyExecutionAdjust(nint NativeObjectPtr)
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
