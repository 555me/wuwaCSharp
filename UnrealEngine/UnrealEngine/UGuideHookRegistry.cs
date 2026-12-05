#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.GuideHookRegistry")]
[UnrealStructLayout(360, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 360)]
public class UGuideHookRegistry : UActorComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.GuideHookRegistry";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_GuideHookComponents;

	private TMap<string, TWeakObjectPtr<AActor>>? _GuideHookComponents;

	public TMap<string, TWeakObjectPtr<AActor>> GuideHookComponents
	{
		get
		{
			FastCheckIsValid();
			return _GuideHookComponents ?? (_GuideHookComponents = new TMap<string, TWeakObjectPtr<AActor>>(NativePtr + __PropertyOffset_GuideHookComponents, this));
		}
		set
		{
			GuideHookComponents.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UGuideHookRegistry()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UGuideHookRegistry(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UGuideHookRegistry()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.GuideHookRegistry");
	}

	protected UGuideHookRegistry(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
