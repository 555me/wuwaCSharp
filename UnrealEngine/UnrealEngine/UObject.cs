using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/CoreUObject.Object")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public abstract class UObject : UnrealUObject, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __ExecuteUbergraph_FunctionParams
	{
		[FieldOffset(0)]
		public int EntryPoint;
	}

	public const string __ObjectPath = "/Script/CoreUObject.Object";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static nint __ExecuteUbergraph_NativeFunctionPtr;

	public static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	[SkipLocalsInit]
	public unsafe virtual void ExecuteUbergraph(int EntryPoint)
	{
		__ExecuteUbergraph_FunctionParams* ptr = (__ExecuteUbergraph_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__ExecuteUbergraph_NativeFunctionPtr, ptr);
		ptr->EntryPoint = EntryPoint;
		UnrealReflectionUtils.CallVirtualUFunction(NativePtr, __ExecuteUbergraph_NativeFunctionPtr, ptr);
	}

	static UObject()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/CoreUObject.Object");
	}

	protected UObject()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UObject(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
