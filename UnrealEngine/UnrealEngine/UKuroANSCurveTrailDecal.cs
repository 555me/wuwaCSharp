using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRenderingRuntimeBPPlugin.KuroANSCurveTrailDecal")]
[UnrealStructLayout(160, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 160)]
public class UKuroANSCurveTrailDecal : UKuroAnimNotifyState, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroRenderingRuntimeBPPlugin.KuroANSCurveTrailDecal";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_AttachSocketName;

	internal static int __PropertyOffset_AttachTransform;

	public unsafe FName AttachSocketName
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_AttachSocketName);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_AttachSocketName) = value;
		}
	}

	public unsafe FTransform AttachTransform
	{
		get
		{
			return *(FTransform*)(NativePtr + __PropertyOffset_AttachTransform);
		}
		set
		{
			*(FTransform*)(NativePtr + __PropertyOffset_AttachTransform) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroANSCurveTrailDecal()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroANSCurveTrailDecal(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UKuroANSCurveTrailDecal()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroRenderingRuntimeBPPlugin.KuroANSCurveTrailDecal");
	}

	protected UKuroANSCurveTrailDecal(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
