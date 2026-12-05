using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroInput.KuroForceFeedbackEffect")]
[UnrealStructLayout(136, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 136)]
public class UKuroForceFeedbackEffect : UForceFeedbackEffect, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroInput.KuroForceFeedbackEffect";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_ColdDowm;

	internal static int __PropertyOffset_Priority;

	internal static int __PropertyOffset_KuroGuid;

	internal static int __PropertyOffset_bUseCurveSynthHaptic;

	public unsafe float ColdDowm
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ColdDowm);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ColdDowm) = value;
		}
	}

	public unsafe int Priority
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_Priority);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_Priority) = value;
		}
	}

	public unsafe FGuid KuroGuid
	{
		get
		{
			return *(FGuid*)(NativePtr + __PropertyOffset_KuroGuid);
		}
		set
		{
			*(FGuid*)(NativePtr + __PropertyOffset_KuroGuid) = value;
		}
	}

	public unsafe bool bUseCurveSynthHaptic
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bUseCurveSynthHaptic);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bUseCurveSynthHaptic) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroForceFeedbackEffect()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroForceFeedbackEffect(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UKuroForceFeedbackEffect()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroInput.KuroForceFeedbackEffect");
	}

	protected UKuroForceFeedbackEffect(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
