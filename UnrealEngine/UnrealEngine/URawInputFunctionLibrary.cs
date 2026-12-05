using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/RawInput.RawInputFunctionLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class URawInputFunctionLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetRegisteredDevices_FunctionParams
	{
		[FieldOffset(0)]
		public byte __Result;
	}

	public new const string __ObjectPath = "/Script/RawInput.RawInputFunctionLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static nint __GetRegisteredDevices_NativeFunctionPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public URawInputFunctionLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public URawInputFunctionLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[SkipLocalsInit]
	public unsafe static TArray<FRegisteredDeviceInfo> GetRegisteredDevices()
	{
		__GetRegisteredDevices_FunctionParams* ptr = (__GetRegisteredDevices_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetRegisteredDevices_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetRegisteredDevices_NativeFunctionPtr, ptr);
		TArray<FRegisteredDeviceInfo> result = new TArray<FRegisteredDeviceInfo>((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UnrealReflectionUtils.DestroyStruct(__GetRegisteredDevices_NativeFunctionPtr, ptr);
		return result;
	}

	static URawInputFunctionLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/RawInput.RawInputFunctionLibrary");
	}

	protected URawInputFunctionLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
