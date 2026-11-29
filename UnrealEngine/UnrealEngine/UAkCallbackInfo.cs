using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/AkAudio.AkCallbackInfo")]
[UnrealStructLayout(56, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 56)]
public class UAkCallbackInfo : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/AkAudio.AkCallbackInfo";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_AkComponent;

	public unsafe UAkComponent? AkComponent
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UAkComponent>((void**)(NativePtr + __PropertyOffset_AkComponent));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_AkComponent), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UAkCallbackInfo()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UAkCallbackInfo(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UAkCallbackInfo()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/AkAudio.AkCallbackInfo");
	}

	protected UAkCallbackInfo(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
