using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.UISelectableStateHolder")]
[UnrealStructLayout(320, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 320)]
public class UUISelectableStateHolder : UUISelectableTransitionComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.UISelectableStateHolder";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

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

	public void SetAllTransitionsEnable(bool bEnable)
	{
		__SetAllTransitionsEnable_Internal(NativePtr, bEnable);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAllTransitionsEnable_Internal(nint @this, bool bEnable);

	static UUISelectableStateHolder()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.UISelectableStateHolder");
	}

	protected UUISelectableStateHolder(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
