using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.SpotLight")]
[UnrealStructLayout(1080, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1080)]
public class ASpotLight : ALight, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __SetOuterConeAngle_FunctionParams
	{
		[FieldOffset(0)]
		public float NewOuterConeAngle;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __SetInnerConeAngle_FunctionParams
	{
		[FieldOffset(0)]
		public float NewInnerConeAngle;
	}

	public new const string __ObjectPath = "/Script/Engine.SpotLight";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_SpotLightComponent;

	private static nint __SetOuterConeAngle_NativeFunctionPtr;

	private static nint __SetInnerConeAngle_NativeFunctionPtr;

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

	[SkipLocalsInit]
	public unsafe void SetOuterConeAngle(float NewOuterConeAngle)
	{
		__SetOuterConeAngle_FunctionParams* ptr = (__SetOuterConeAngle_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetOuterConeAngle_NativeFunctionPtr, ptr);
		ptr->NewOuterConeAngle = NewOuterConeAngle;
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetOuterConeAngle_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetInnerConeAngle(float NewInnerConeAngle)
	{
		__SetInnerConeAngle_FunctionParams* ptr = (__SetInnerConeAngle_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetInnerConeAngle_NativeFunctionPtr, ptr);
		ptr->NewInnerConeAngle = NewInnerConeAngle;
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetInnerConeAngle_NativeFunctionPtr, ptr);
	}

	static ASpotLight()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.SpotLight");
	}

	protected ASpotLight(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
