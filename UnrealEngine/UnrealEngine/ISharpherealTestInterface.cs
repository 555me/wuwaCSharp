using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/SharpherealTest.SharpherealTestInterface")]
public interface ISharpherealTestInterface : IUnrealNativeInterface, IUnrealInterface, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __Get1_FunctionParams
	{
		[FieldOffset(0)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __Cast_FunctionParams
	{
		[FieldOffset(0)]
		public nint Src;

		[FieldOffset(8)]
		public FScriptInterface Out;

		[FieldOffset(24)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 36)]
	protected ref struct __Add_FunctionParams
	{
		[FieldOffset(0)]
		public FVector A;

		[FieldOffset(12)]
		public FVector B;

		[FieldOffset(24)]
		public FVector __Result;
	}

	const string __ObjectPath = "/Script/SharpherealTest.SharpherealTestInterface";

	int InterfaceOffset();

	[SkipLocalsInit]
	unsafe int Get1()
	{
		__Get1_FunctionParams* ptr = (__Get1_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(ISharpherealTestInterface_ReflectionImplementationFields.__Get1_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, ISharpherealTestInterface_ReflectionImplementationFields.__Get1_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	unsafe bool Cast(UObject? Src, ref ISharpherealTestInterface? Out)
	{
		__Cast_FunctionParams* ptr = (__Cast_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(ISharpherealTestInterface_ReflectionImplementationFields.__Cast_NativeFunctionPtr, ptr);
		ptr->Src = Src?.NativePtr ?? IntPtr.Zero;
		ptr->Out = new FScriptInterface(Out, Out?.InterfaceOffset() ?? 0);
		UnrealReflectionUtils.CallUFunction(NativePtr, ISharpherealTestInterface_ReflectionImplementationFields.__Cast_NativeFunctionPtr, ptr);
		Out = BuiltinUtils.GetOrCreateUObjectByNativePointer(ptr->Out.ObjectPointer) as ISharpherealTestInterface;
		return ptr->__Result;
	}

	[SkipLocalsInit]
	unsafe FVector Add(in FVector A, in FVector B)
	{
		__Add_FunctionParams* ptr = (__Add_FunctionParams*)(((long)stackalloc byte[51] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(ISharpherealTestInterface_ReflectionImplementationFields.__Add_NativeFunctionPtr, ptr);
		ptr->A = A;
		ptr->B = B;
		UnrealReflectionUtils.CallUFunction(NativePtr, ISharpherealTestInterface_ReflectionImplementationFields.__Add_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}
}
