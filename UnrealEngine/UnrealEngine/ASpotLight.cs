using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.SpotLight")]
[UnrealStructLayout(1096, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1096)]
public class ASpotLight : ALight, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.SpotLight";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_SpotLightComponent;

	public unsafe USpotLightComponent? SpotLightComponent
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USpotLightComponent>((void**)(NativePtr + __PropertyOffset_SpotLightComponent));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_SpotLightComponent), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public ASpotLight()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public ASpotLight(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetOuterConeAngle(float NewOuterConeAngle)
	{
		__SetOuterConeAngle_Internal(NativePtr, NewOuterConeAngle);
	}

	public void SetInnerConeAngle(float NewInnerConeAngle)
	{
		__SetInnerConeAngle_Internal(NativePtr, NewInnerConeAngle);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetOuterConeAngle_Internal(nint @this, float NewOuterConeAngle);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetInnerConeAngle_Internal(nint @this, float NewInnerConeAngle);

	static ASpotLight()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.SpotLight");
	}

	protected ASpotLight(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
