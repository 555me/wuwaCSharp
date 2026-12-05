using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.UISelectableStateHolder")]
[UnrealStructLayout(320, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 320)]
public class UUISelectableStateHolder : UUISelectableTransitionComponent, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __SetAllTransitionsEnable_FunctionParams
	{
		[FieldOffset(0)]
		public bool bEnable;
	}

	public new const string __ObjectPath = "/Script/LGUI.UISelectableStateHolder";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static nint __SetAllTransitionsEnable_NativeFunctionPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UUISelectableStateHolder()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UUISelectableStateHolder(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[SkipLocalsInit]
	public unsafe void SetAllTransitionsEnable(bool bEnable)
	{
		__SetAllTransitionsEnable_FunctionParams* ptr = (__SetAllTransitionsEnable_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetAllTransitionsEnable_NativeFunctionPtr, ptr);
		ptr->bEnable = bEnable;
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetAllTransitionsEnable_NativeFunctionPtr, ptr);
	}

	static UUISelectableStateHolder()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.UISelectableStateHolder");
	}

	protected UUISelectableStateHolder(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
