using System;
using System.Runtime.CompilerServices;
using CSharpScript.Game.Common.Event;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/LevelGamePlay/AreaBlockingVolume/TsAreaBlockingVolume.TsAreaBlockingVolume_C")]
public class TsAreaBlockingVolume : ATriggerBox, IStaticVariableResetter, IUnrealUObject, IUnrealObject
{
	private static double lastLogTime;

	private const int LOG_INTERVAL = 5000;

	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/LevelGamePlay/AreaBlockingVolume/TsAreaBlockingVolume.TsAreaBlockingVolume_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_AreaId;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe int AreaId
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_AreaId);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_AreaId) = value;
		}
	}

	static TsAreaBlockingVolume()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void NotifyEnterArea()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAreaBlockingVolume) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("NotifyEnterArea"), StaticClass(), ref num, ref num2))
		{
			NotifyEnterArea_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void NotifyEnterArea_Implementation()
	{
		if (Time.Instance.PlayerTime - lastLogTime >= 5000.0)
		{
			lastLogTime = Time.Instance.PlayerTime;
			Log.Instance.Info((ELogModule)6, (ELogAuthor)62, $"AreaBlockingVolume:进入区域{AreaId}", default(ReadOnlySpan<(string, object)>));
		}
		EventSystem.Instance.Emit(EEventName.EnterAreaNotify, AreaId);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void ReceiveHit(UPrimitiveComponent? myComp, AActor? other, UPrimitiveComponent? otherComp, bool bSelfMoved, FVector hitLocation, FVector hitNormal, FVector normalImpulse, in FHitResult? hit)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAreaBlockingVolume) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveHit"), StaticClass(), ref num, ref num2))
		{
			ReceiveHit_Implementation(myComp, other, otherComp, bSelfMoved, hitLocation, hitNormal, normalImpulse, in hit);
			return;
		}
		__ReceiveHit_FunctionParams* ptr = (__ReceiveHit_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__ReceiveHit_FunctionParams)ptr).MyComp = ((myComp != null) ? ((UnrealObject)myComp).NativePtr : 0);
		((__ReceiveHit_FunctionParams)ptr).Other = ((other != null) ? ((UnrealObject)other).NativePtr : 0);
		((__ReceiveHit_FunctionParams)ptr).OtherComp = ((otherComp != null) ? ((UnrealObject)otherComp).NativePtr : 0);
		((__ReceiveHit_FunctionParams)ptr).bSelfMoved = bSelfMoved;
		Unsafe.Write(&((__ReceiveHit_FunctionParams)ptr).HitLocation, hitLocation);
		Unsafe.Write(&((__ReceiveHit_FunctionParams)ptr).HitNormal, hitNormal);
		Unsafe.Write(&((__ReceiveHit_FunctionParams)ptr).NormalImpulse, normalImpulse);
		UScriptStructStackOnlyPtr val = FHitResult.StaticStruct();
		byte* num3 = &((__ReceiveHit_FunctionParams)ptr).Hit;
		FHitResult? obj = hit;
		UnrealReflectionUtils.CopyNativeStruct(val, (nint)num3, (obj != null) ? ((UnrealObject)obj).NativePtr : 0, 1, false);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void ReceiveHit_Implementation(UPrimitiveComponent? myComp, AActor? other, UPrimitiveComponent? otherComp, bool bSelfMoved, FVector hitLocation, FVector hitNormal, FVector normalImpulse, in FHitResult? hit)
	{
		NotifyEnterArea();
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		lastLogTime = 0.0;
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/LevelGamePlay/AreaBlockingVolume/TsAreaBlockingVolume.TsAreaBlockingVolume_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsAreaBlockingVolume()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsAreaBlockingVolume(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsAreaBlockingVolume(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected virtual void __CPPCALL_NotifyEnterArea_Implementation()
	{
		NotifyEnterArea_Implementation();
	}

	protected unsafe virtual void __CPPCALL_ReceiveHit_Implementation(__ReceiveHit_FunctionParams* __Params)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected Obj, but got Unknown
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		UPrimitiveComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UPrimitiveComponent>(((__ReceiveHit_FunctionParams)__Params).MyComp);
		AActor orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(((__ReceiveHit_FunctionParams)__Params).Other);
		UPrimitiveComponent orCreateUObjectByNativePointer3 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UPrimitiveComponent>(((__ReceiveHit_FunctionParams)__Params).OtherComp);
		FHitResult hit = new FHitResult((nint)(&((__ReceiveHit_FunctionParams)__Params).Hit), true, true);
		ReceiveHit_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2, orCreateUObjectByNativePointer3, ((__ReceiveHit_FunctionParams)__Params).bSelfMoved, ((__ReceiveHit_FunctionParams)__Params).HitLocation, ((__ReceiveHit_FunctionParams)__Params).HitNormal, ((__ReceiveHit_FunctionParams)__Params).NormalImpulse, in hit);
	}
}
