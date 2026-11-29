using System;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Render.RuntimeBP.Effect;
using CSharpScript.Game.Effect;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/Effect/TsEffectActor.TsEffectActor_C")]
public class TsEffectActor : AActor, IBPI_EffectInterface_C, IUnrealBlueprintInterface, IUnrealInterface, IUnrealObject, IUnrealUObject
{
	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __GetHandle_FunctionParams
	{
		[FieldOffset(0)]
		public int handle;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __SetHandle_FunctionParams
	{
		[FieldOffset(0)]
		public int handle;
	}

	public EffectActorPoolEnum InPool;

	private int? HandleId = 0;

	private string EffectPath = "";

	private EEffectType EffectType = EEffectType.Scene;

	public int OwnerEntityId;

	private float? TimeScale = 1f;

	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/Effect/TsEffectActor.TsEffectActor_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_DefaultSceneRoot;

	public unsafe USceneComponent? DefaultSceneRoot => BuiltinUtils.ObjectPropertyGetter<USceneComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DefaultSceneRoot));

	public void SetEffectHandle(int handleId = 0, string path = "", EEffectType type = EEffectType.Scene)
	{
		HandleId = handleId;
		EffectPath = path;
		EffectType = type;
	}

	public void SetTimeScale(float timeScale)
	{
		if (TimeScale != timeScale)
		{
			TimeScale = timeScale;
		}
	}

	public float GetTimeScale()
	{
		return TimeScale ?? 1f;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void GetHandle(ref int handle)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsEffectActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("GetHandle"), StaticClass(), ref num, ref num2))
		{
			GetHandle_Implementation(ref handle);
			return;
		}
		__GetHandle_FunctionParams* ptr = (__GetHandle_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->handle = handle;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		handle = ptr->handle;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void GetHandle_Implementation(ref int handle)
	{
		((IBPI_EffectInterface_C)this).GetHandle(ref handle);
	}

	void IBPI_EffectInterface_C.GetHandle(ref int handle)
	{
		handle = HandleId.GetValueOrDefault();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void SetHandle(int handle)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsEffectActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("SetHandle"), StaticClass(), ref num, ref num2))
		{
			SetHandle_Implementation(handle);
			return;
		}
		__SetHandle_FunctionParams* ptr = (__SetHandle_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->handle = handle;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void SetHandle_Implementation(int handle)
	{
		((IBPI_EffectInterface_C)this).SetHandle(handle);
	}

	void IBPI_EffectInterface_C.SetHandle(int handle)
	{
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void RemoveHandle()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsEffectActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("RemoveHandle"), StaticClass(), ref num, ref num2))
		{
			RemoveHandle_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void RemoveHandle_Implementation()
	{
		((IBPI_EffectInterface_C)this).RemoveHandle();
	}

	void IBPI_EffectInterface_C.RemoveHandle()
	{
		HandleId = 0;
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
		if (((object)this).GetType() == typeof(TsEffectActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveEndPlay"), StaticClass(), ref num, ref num2))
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

	protected void ReceiveEndPlay_Implementation(EEndPlayReason endPlayReason)
	{
	}

	public void StopEffect(string reason, bool immediately = false, bool destroyActor = false)
	{
		if (EffectSystem.Instance.IsValid(HandleId.GetValueOrDefault()))
		{
			EffectSystem.Instance.StopEffectById(HandleId.GetValueOrDefault(), reason, immediately, destroyActor);
		}
	}

	public string GetEffectPath()
	{
		return EffectPath;
	}

	public EEffectType GetEffectType()
	{
		return EffectType;
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/Effect/TsEffectActor.TsEffectActor_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsEffectActor()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsEffectActor(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsEffectActor(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe virtual void __CPPCALL_GetHandle_Implementation(__GetHandle_FunctionParams* __Params)
	{
		GetHandle_Implementation(ref __Params->handle);
	}

	protected unsafe virtual void __CPPCALL_SetHandle_Implementation(__SetHandle_FunctionParams* __Params)
	{
		SetHandle_Implementation(__Params->handle);
	}

	protected virtual void __CPPCALL_RemoveHandle_Implementation()
	{
		RemoveHandle_Implementation();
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
}
