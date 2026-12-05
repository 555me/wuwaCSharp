using System;
using System.Runtime.CompilerServices;
using AkiClient.Game.Aki.Data.Common.Struct;
using AkiClient.Game.Aki.Data.Recorder;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/Recorder/TsRecordGameplayCue.TsRecordGameplayCue_C")]
public class TsRecordGameplayCue : AKuroRecordEffect, IUnrealUObject, IUnrealObject
{
	[StaticVariableRuleIgnore]
	private static readonly Vector TmpVector = Vector.Create();

	[StaticVariableRuleIgnore]
	private static readonly Vector TmpVector2 = Vector.Create();

	private float CurrentTime;

	private int CurrentIndex;

	private USplineComponent? SplineComponent;

	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/Recorder/TsRecordGameplayCue.TsRecordGameplayCue_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_Path;

	private static int __PropertyOffset_Position0;

	private static int __PropertyOffset_BeamData;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string Path
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Path));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Path), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe FVector Position0
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Position0));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Position0), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe BP_GameplayCueBeamDataAsset_C? BeamData
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<BP_GameplayCueBeamDataAsset_C>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_BeamData));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_BeamData), (IUnrealUObject)(object)value);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void ReceiveBeginPlay()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsRecordGameplayCue) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveBeginPlay"), StaticClass(), ref num, ref num2))
		{
			ReceiveBeginPlay_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected virtual void ReceiveBeginPlay_Implementation()
	{
		((AActor)this).SetActorTickEnabled(false);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void ReceiveEndPlay(EEndPlayReason endPlayReason)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsRecordGameplayCue) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveEndPlay"), StaticClass(), ref num, ref num2))
		{
			ReceiveEndPlay_Implementation(endPlayReason);
			return;
		}
		__ReceiveEndPlay_FunctionParams* ptr = (__ReceiveEndPlay_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__ReceiveEndPlay_FunctionParams)ptr).EndPlayReason = (TEnumAsByte<EEndPlayReason>)(byte)endPlayReason;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected virtual void ReceiveEndPlay_Implementation(EEndPlayReason endPlayReason)
	{
		((AKuroRecordEffect)this).OnStop();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void OnPlay()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsRecordGameplayCue) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("OnPlay"), StaticClass(), ref num, ref num2))
		{
			OnPlay_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected virtual void OnPlay_Implementation()
	{
		SpawnHookActorRecord();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void OnStop()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsRecordGameplayCue) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("OnStop"), StaticClass(), ref num, ref num2))
		{
			OnStop_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected virtual void OnStop_Implementation()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		TArray<UActorComponent> val = ((AActor)this).K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(UNiagaraComponent.StaticClass()));
		for (int num = val.Num() - 1; num >= 0; num--)
		{
			((AActor)this).K2_DestroyComponent(val.Get(num));
		}
		((AActor)this).SetActorTickEnabled(false);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void ReceiveTick(float deltaSeconds)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsRecordGameplayCue) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveTick"), StaticClass(), ref num, ref num2))
		{
			ReceiveTick_Implementation(deltaSeconds);
			return;
		}
		__ReceiveTick_FunctionParams* ptr = (__ReceiveTick_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__ReceiveTick_FunctionParams)ptr).DeltaSeconds = deltaSeconds;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected virtual void ReceiveTick_Implementation(float deltaSeconds)
	{
		CurrentTime += deltaSeconds;
		if (BeamData == null)
		{
			return;
		}
		int num = BeamData.TimeLine.Num();
		if (num >= 1)
		{
			while (CurrentIndex < num && BeamData.TimeLine.Get(CurrentIndex) < CurrentTime)
			{
				CurrentIndex++;
			}
			SVectorArray sVectorArray = BeamData.PointPositions.Get(CurrentIndex);
			if (BeamData.TimeLine.Get(CurrentIndex) < CurrentTime)
			{
				SetSpline(1f, sVectorArray, sVectorArray);
			}
			else if (CurrentIndex > 1)
			{
				SVectorArray prevData = BeamData.PointPositions.Get(CurrentIndex - 1);
				float num2 = BeamData.TimeLine.Get(CurrentIndex - 1);
				float num3 = BeamData.TimeLine.Get(CurrentIndex);
				SetSpline((CurrentTime - num2) / (num3 - num2), prevData, sVectorArray);
			}
		}
	}

	private void SpawnHookActorRecord()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected Obj, but got Unknown
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Expected Obj, but got Unknown
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		UNiagaraSystem val = ResourceSystem.Instance.Load<UNiagaraSystem>(Path, "js_undefined");
		if (val != null && ((UnrealObject)val).IsValid() && ((UnrealObject)this).IsValid())
		{
			UNiagaraComponent val2 = (UNiagaraComponent)((AActor)this).AddComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UNiagaraComponent.StaticClass()), false, ref MathUtils.Instance.DefaultTransform, false, default(FName));
			val2.SetAsset(val, true);
			if (BeamData == null)
			{
				((AActor)this).SetActorTickEnabled(false);
				FVector val3 = UKismetMathLibrary.WD_WorldToLocal((UObject)(object)GlobalData.World, new FVectorDouble((double)Position0.X, (double)Position0.Y, (double)Position0.Z));
				val2.SetNiagaraVariableVec3("End", val3);
			}
			else
			{
				((AActor)this).SetActorTickEnabled(true);
				SplineComponent = (USplineComponent)((AActor)this).AddComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(USplineComponent.StaticClass()), false, ref MathUtils.Instance.DefaultTransform, false, default(FName));
				SplineComponent.ClearSplinePoints(true);
				UKuroRenderingRuntimeBPPluginBPLibrary.SetNiagaraSplineComponent(val2, "NewSpline", SplineComponent);
			}
		}
	}

	private void SetSpline(float alpha, SVectorArray prevData, SVectorArray nextData)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected Obj, but got Unknown
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		if (SplineComponent == null)
		{
			return;
		}
		int numberOfSplinePoints = SplineComponent.GetNumberOfSplinePoints();
		int num = prevData.Vectors.Num();
		int num2 = nextData.Vectors.Num();
		if (num == 0 || num2 == 0)
		{
			return;
		}
		int num3 = Math.Max(num, num2);
		if (numberOfSplinePoints < num3)
		{
			for (int i = numberOfSplinePoints; i < num3; i++)
			{
				int num4 = i;
				FSplinePoint val = new FSplinePoint
				{
					InputKey = num4,
					Scale = FVector.OneVector,
					Type = TEnumAsByte<ESplinePointType>.op_Implicit((ESplinePointType)0)
				};
				SplineComponent.AddPoint(ref val, true);
			}
		}
		else if (numberOfSplinePoints > num3)
		{
			for (int num5 = numberOfSplinePoints - 1; num5 >= num3; num5--)
			{
				SplineComponent.RemoveSplinePoint(num5, true);
			}
		}
		for (int j = 0; j < num3; j++)
		{
			Vector tmpVector = TmpVector;
			FVectorDouble val2 = prevData.Vectors.Get(Math.Min(j, num - 1));
			tmpVector.FromUeVector(ref val2);
			Vector tmpVector2 = TmpVector2;
			val2 = nextData.Vectors.Get(Math.Min(j, num2 - 1));
			tmpVector2.FromUeVector(ref val2);
			Vector.Lerp(TmpVector, TmpVector2, (double)alpha, TmpVector);
			USplineComponent? splineComponent = SplineComponent;
			int num6 = j;
			val2 = TmpVector.ToUeVector(false);
			splineComponent.D_SetLocationAtSplinePoint(num6, ref val2, (ESplineCoordinateSpace)1, true);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/Recorder/TsRecordGameplayCue.TsRecordGameplayCue_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsRecordGameplayCue()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsRecordGameplayCue(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsRecordGameplayCue(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected virtual void __CPPCALL_ReceiveBeginPlay_Implementation()
	{
		ReceiveBeginPlay_Implementation();
	}

	protected unsafe virtual void __CPPCALL_ReceiveEndPlay_Implementation(__ReceiveEndPlay_FunctionParams* __Params)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		EEndPlayReason endPlayReason = TEnumAsByte<EEndPlayReason>.op_Implicit(((__ReceiveEndPlay_FunctionParams)__Params).EndPlayReason);
		ReceiveEndPlay_Implementation(endPlayReason);
	}

	protected virtual void __CPPCALL_OnPlay_Implementation()
	{
		OnPlay_Implementation();
	}

	protected virtual void __CPPCALL_OnStop_Implementation()
	{
		OnStop_Implementation();
	}

	protected unsafe virtual void __CPPCALL_ReceiveTick_Implementation(__ReceiveTick_FunctionParams* __Params)
	{
		ReceiveTick_Implementation(((__ReceiveTick_FunctionParams)__Params).DeltaSeconds);
	}
}
