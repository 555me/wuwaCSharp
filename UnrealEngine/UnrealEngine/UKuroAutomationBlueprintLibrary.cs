using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroAutomationTool.KuroAutomationBlueprintLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroAutomationBlueprintLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 2)]
	protected ref struct __DefaultValueTest_FunctionParams
	{
		[FieldOffset(0)]
		public bool bExpected;

		[FieldOffset(1)]
		public bool bDefault;
	}

	public new const string __ObjectPath = "/Script/KuroAutomationTool.KuroAutomationBlueprintLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static nint __DefaultValueTest_NativeFunctionPtr;

	private static nint __CallMemoryOverrun_NativeFunctionPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroAutomationBlueprintLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroAutomationBlueprintLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[SkipLocalsInit]
	public unsafe static void DefaultValueTest(bool bExpected, bool bDefault = true)
	{
		__DefaultValueTest_FunctionParams* ptr = (__DefaultValueTest_FunctionParams*)(((long)stackalloc byte[17] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__DefaultValueTest_NativeFunctionPtr, ptr);
		ptr->bExpected = bExpected;
		ptr->bDefault = bDefault;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __DefaultValueTest_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void CallMemoryOverrun()
	{
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __CallMemoryOverrun_NativeFunctionPtr, null);
	}

	static UKuroAutomationBlueprintLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroAutomationTool.KuroAutomationBlueprintLibrary");
	}

	protected UKuroAutomationBlueprintLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
