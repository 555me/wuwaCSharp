using System;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/Render/Effect/EffectViewComponent.EffectViewComponent_C")]
public class EffectViewComponent : USceneComponent, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __EditorTick_FunctionParams
	{
		[FieldOffset(0)]
		public float deltaSecond;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __SetAutoPlay_FunctionParams
	{
		[FieldOffset(0)]
		public bool autoPlay;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __Stop_FunctionParams
	{
		[FieldOffset(0)]
		public bool immediately;
	}

	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/Render/Effect/EffectViewComponent.EffectViewComponent_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void EditorTick(float deltaSecond)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(EffectViewComponent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("EditorTick"), StaticClass(), ref num, ref num2))
		{
			EditorTick_Implementation(deltaSecond);
			return;
		}
		__EditorTick_FunctionParams* ptr = (__EditorTick_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->deltaSecond = deltaSecond;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void EditorTick_Implementation(float deltaSecond)
	{
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void SetAutoPlay(bool autoPlay)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(EffectViewComponent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("SetAutoPlay"), StaticClass(), ref num, ref num2))
		{
			SetAutoPlay_Implementation(autoPlay);
			return;
		}
		__SetAutoPlay_FunctionParams* ptr = (__SetAutoPlay_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->autoPlay = autoPlay;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void SetAutoPlay_Implementation(bool autoPlay)
	{
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void Play()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(EffectViewComponent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("Play"), StaticClass(), ref num, ref num2))
		{
			Play_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void Play_Implementation()
	{
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void Stop(bool immediately = false)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(EffectViewComponent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("Stop"), StaticClass(), ref num, ref num2))
		{
			Stop_Implementation(immediately);
			return;
		}
		__Stop_FunctionParams* ptr = (__Stop_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->immediately = immediately;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void Stop_Implementation(bool immediately = false)
	{
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/Render/Effect/EffectViewComponent.EffectViewComponent_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public EffectViewComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public EffectViewComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected EffectViewComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe virtual void __CPPCALL_EditorTick_Implementation(__EditorTick_FunctionParams* __Params)
	{
		EditorTick_Implementation(__Params->deltaSecond);
	}

	protected unsafe virtual void __CPPCALL_SetAutoPlay_Implementation(__SetAutoPlay_FunctionParams* __Params)
	{
		SetAutoPlay_Implementation(__Params->autoPlay);
	}

	protected virtual void __CPPCALL_Play_Implementation()
	{
		Play_Implementation();
	}

	protected unsafe virtual void __CPPCALL_Stop_Implementation(__Stop_FunctionParams* __Params)
	{
		Stop_Implementation(__Params->immediately);
	}
}
