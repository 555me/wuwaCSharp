using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.UITextureActor")]
[UnrealStructLayout(1672, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1672)]
public class AUITextureActor : AUIBaseActor, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.UITextureActor";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_UITexture;

	public unsafe UUITexture? UITexture
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UUITexture>((void**)(NativePtr + __PropertyOffset_UITexture));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_UITexture), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public AUITextureActor()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public AUITextureActor(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static AUITextureActor()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.UITextureActor");
	}

	protected AUITextureActor(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
