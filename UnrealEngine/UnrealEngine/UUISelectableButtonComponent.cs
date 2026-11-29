using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.UISelectableButtonComponent")]
[UnrealStructLayout(1696, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1696)]
public class UUISelectableButtonComponent : UUIButtonComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.UISelectableButtonComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UUISelectableButtonComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UUISelectableButtonComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetForceSelect(bool forceSelect)
	{
		__SetForceSelect_Internal(NativePtr, forceSelect);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetForceSelect_Internal(nint @this, bool forceSelect);

	static UUISelectableButtonComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.UISelectableButtonComponent");
	}

	protected UUISelectableButtonComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
