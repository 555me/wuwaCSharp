using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.LGUI_UIRaycaster")]
[UnrealStructLayout(656, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 656)]
public class ULGUI_UIRaycaster : ULGUIBaseRaycaster, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.LGUI_UIRaycaster";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_uiSortDependOnDistanceThreshold;

	public unsafe float uiSortDependOnDistanceThreshold
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_uiSortDependOnDistanceThreshold);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_uiSortDependOnDistanceThreshold) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public ULGUI_UIRaycaster()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public ULGUI_UIRaycaster(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static ULGUI_UIRaycaster()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.LGUI_UIRaycaster");
	}

	protected ULGUI_UIRaycaster(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
