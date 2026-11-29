using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.ForceFeedbackEffect")]
[UnrealStructLayout(88, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 88)]
public class UForceFeedbackEffect : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.ForceFeedbackEffect";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Duration;

	public unsafe float Duration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_Duration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_Duration) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UForceFeedbackEffect()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UForceFeedbackEffect(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UForceFeedbackEffect()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.ForceFeedbackEffect");
	}

	protected UForceFeedbackEffect(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
