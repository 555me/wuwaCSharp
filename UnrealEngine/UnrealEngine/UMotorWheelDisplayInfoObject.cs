#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroAnim.MotorWheelDisplayInfoObject")]
[UnrealStructLayout(64, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 64)]
public class UMotorWheelDisplayInfoObject : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroAnim.MotorWheelDisplayInfoObject";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_DisplayInfos;

	private TArray<FMotorWheelDisplayInfo>? _DisplayInfos;

	public TArray<FMotorWheelDisplayInfo> DisplayInfos
	{
		get
		{
			FastCheckIsValid();
			return _DisplayInfos ?? (_DisplayInfos = new TArray<FMotorWheelDisplayInfo>(NativePtr + __PropertyOffset_DisplayInfos, this));
		}
		set
		{
			DisplayInfos.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UMotorWheelDisplayInfoObject()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UMotorWheelDisplayInfoObject(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UMotorWheelDisplayInfoObject()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroAnim.MotorWheelDisplayInfoObject");
	}

	protected UMotorWheelDisplayInfoObject(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
