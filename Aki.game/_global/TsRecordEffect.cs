using System;
using CSharpScript.Core.Common;
using CSharpScript.Game.Effect;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/Recorder/TsRecordEffect.TsRecordEffect_C")]
public class TsRecordEffect : AKuroRecordEffect, IUnrealUObject, IUnrealObject
{
	private int EffectHandle;

	private bool Playing;

	private bool LastHidden;

	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/Recorder/TsRecordEffect.TsRecordEffect_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_EffectModelDataPath;

	private static int __PropertyOffset_LifeTimeType;

	private static int __PropertyOffset_EffectModelData;

	private static int __PropertyOffset_ManualProcessTime;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string EffectModelDataPath
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_EffectModelDataPath));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_EffectModelDataPath), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe int LifeTimeType
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_LifeTimeType);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_LifeTimeType) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe UEffectModelBase? EffectModelData
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UEffectModelBase>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_EffectModelData));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_EffectModelData), (IUnrealUObject)(object)value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float ManualProcessTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ManualProcessTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ManualProcessTime) = value;
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void ReceiveBeginPlay()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsRecordEffect) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveBeginPlay"), StaticClass(), ref num, ref num2))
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
		((AActor)this).SetActorTickEnabled(true);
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
		if (((object)this).GetType() == typeof(TsRecordEffect) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveEndPlay"), StaticClass(), ref num, ref num2))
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
		if (EffectSystem.Instance.IsValid(EffectHandle))
		{
			EffectSystem.Instance.StopEffectById(EffectHandle, "[TsRecordEffect.ReceiveEndPlay]", immediately: true);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void ReceiveTick(float delta)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsRecordEffect) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveTick"), StaticClass(), ref num, ref num2))
		{
			ReceiveTick_Implementation(delta);
			return;
		}
		__ReceiveTick_FunctionParams* ptr = (__ReceiveTick_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__ReceiveTick_FunctionParams)ptr).DeltaSeconds = delta;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected virtual void ReceiveTick_Implementation(float delta)
	{
		if (Playing && EffectModelData == null && !string.IsNullOrEmpty(EffectModelDataPath))
		{
			TryAddEffectView();
		}
		if (EffectHandle != 0)
		{
			if (!Info.Instance.IsGameRunning())
			{
				EffectSystem.Instance.TickHandleInEditor(EffectHandle, delta);
			}
			if (LifeTimeType == 3 && ManualProcessTime > -1f)
			{
				EffectSystem.Instance.HandleSeekToTimeWithProcess(EffectHandle, ManualProcessTime, seekContinue: true, delta);
			}
			if (LastHidden != ((AActor)this).bHidden)
			{
				LastHidden = ((AActor)this).bHidden;
				EffectSystem.Instance.SetEffectHidden(EffectHandle, ((AActor)this).bHidden);
			}
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void OnPlay()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsRecordEffect) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("OnPlay"), StaticClass(), ref num, ref num2))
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
		Playing = true;
		TryAddEffectView();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void OnStop()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsRecordEffect) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("OnStop"), StaticClass(), ref num, ref num2))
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
		Playing = false;
		if (EffectSystem.Instance.IsValid(EffectHandle))
		{
			EffectSystem.Instance.StopEffectById(EffectHandle, "[TsRecordEffect.OnStop]", immediately: false);
		}
	}

	private void TryAddEffectView()
	{
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		if (EffectModelData == null)
		{
			if (string.IsNullOrEmpty(EffectModelDataPath))
			{
				Log.Instance.Error((ELogModule)174, (ELogAuthor)6, "No EffectModelData", new ReadOnlySpan<(string, object)>(("Actor", (object)this)));
				return;
			}
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Actor", this);
			buffer[1] = ("Path", EffectModelDataPath);
			instance.Warn((ELogModule)174, (ELogAuthor)6, "No EffectModelData but TryLoad", (ReadOnlySpan<(string, object)>)buffer);
			EffectModelData = ResourceSystem.Instance.Load<UEffectModelBase>(EffectModelDataPath, "js_undefined");
		}
		if (EffectHandle != 0)
		{
			return;
		}
		string pathName = UKismetSystemLibrary.GetPathName((UObject)(object)EffectModelData);
		FTransformDouble value = ((AActor)this).D_GetTransform();
		EffectHandle = EffectSystem.Instance.SpawnEffect((UObject?)(object)this, new Nullable(value), pathName, "[TsRecordEffect.TryAddEffectView]", new EffectContext(null, (UObject?)(object)this), EEffectType.Fight, (int h) =>
		{
			if (LifeTimeType == 3)
			{
				EffectSystem.Instance.FreezeHandle(h, freeze: true);
			}
		});
		if (EffectSystem.Instance.IsValid(EffectHandle))
		{
			EffectSystem.Instance.GetEffectActor(EffectHandle).K2_AttachToActor((AActor?)(object)this, (Nullable)null, (EAttachmentRule)2, (EAttachmentRule)2, (EAttachmentRule)2, bWeldSimulatedBodies: false);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/Recorder/TsRecordEffect.TsRecordEffect_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsRecordEffect()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsRecordEffect(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsRecordEffect(nint NativeObjectPtr)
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

	protected unsafe virtual void __CPPCALL_ReceiveTick_Implementation(__ReceiveTick_FunctionParams* __Params)
	{
		ReceiveTick_Implementation(((__ReceiveTick_FunctionParams)__Params).DeltaSeconds);
	}

	protected virtual void __CPPCALL_OnPlay_Implementation()
	{
		OnPlay_Implementation();
	}

	protected virtual void __CPPCALL_OnStop_Implementation()
	{
		OnStop_Implementation();
	}
}
