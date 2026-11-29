using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/SharpherealTest.SharpherealTestInterface2")]
public interface ISharpherealTestInterface2 : IUnrealNativeInterface, IUnrealInterface, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __Get2_FunctionParams
	{
		[FieldOffset(0)]
		public int __Result;
	}

	const string __ObjectPath = "/Script/SharpherealTest.SharpherealTestInterface2";

	int InterfaceOffset();

	[SkipLocalsInit]
	unsafe int Get2()
	{
		__Get2_FunctionParams* ptr = (__Get2_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(ISharpherealTestInterface2_ReflectionImplementationFields.__Get2_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, ISharpherealTestInterface2_ReflectionImplementationFields.__Get2_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}
}
