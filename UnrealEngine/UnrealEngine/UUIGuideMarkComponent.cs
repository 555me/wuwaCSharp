#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.UIGuideMarkComponent")]
[UnrealStructLayout(336, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 336)]
public class UUIGuideMarkComponent : UActorComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.UIGuideMarkComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Type;

	internal static int __PropertyOffset_Name;

	internal static int __PropertyOffset_Children;

	private TMap<string, TWeakObjectPtr<AActor>>? _Children;

	public unsafe EUIGuideMarkType Type
	{
		get
		{
			return *(EUIGuideMarkType*)(NativePtr + __PropertyOffset_Type);
		}
		set
		{
			*(EUIGuideMarkType*)(NativePtr + __PropertyOffset_Type) = value;
		}
	}

	public unsafe string Name
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_Name));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_Name), value);
		}
	}

	public TMap<string, TWeakObjectPtr<AActor>> Children
	{
		get
		{
			FastCheckIsValid();
			return _Children ?? (_Children = new TMap<string, TWeakObjectPtr<AActor>>(NativePtr + __PropertyOffset_Children, this));
		}
		set
		{
			Children.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UUIGuideMarkComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UUIGuideMarkComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UUIGuideMarkComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.UIGuideMarkComponent");
	}

	protected UUIGuideMarkComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
