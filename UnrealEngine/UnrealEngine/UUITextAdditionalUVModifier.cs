using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.UITextAdditionalUVModifier")]
[UnrealStructLayout(256, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 256)]
public class UUITextAdditionalUVModifier : UUIGeometryModifierBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.UITextAdditionalUVModifier";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UUITextAdditionalUVModifier()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UUITextAdditionalUVModifier(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetAdditionalUV(int AdditionalUVChannel, in FVector2D UV)
	{
		__SetAdditionalUV_Internal(NativePtr, AdditionalUVChannel, in UV);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAdditionalUV_Internal(nint @this, int AdditionalUVChannel, in FVector2D UV);

	static UUITextAdditionalUVModifier()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.UITextAdditionalUVModifier");
	}

	protected UUITextAdditionalUVModifier(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
