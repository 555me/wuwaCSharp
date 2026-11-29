#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/RoadNetNavigationRuntime.RoadNetNavigationPath")]
[UnrealStructLayout(72, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 72)]
public class URoadNetNavigationPath : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/RoadNetNavigationRuntime.RoadNetNavigationPath";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_PathPoints;

	private TArray<FVector>? _PathPoints;

	internal static int __PropertyOffset_Length;

	internal static int __PropertyOffset_IsPartial;

	public TArray<FVector> PathPoints
	{
		get
		{
			FastCheckIsValid();
			return _PathPoints ?? (_PathPoints = new TArray<FVector>(NativePtr + __PropertyOffset_PathPoints, this));
		}
		set
		{
			PathPoints.CopyAssign(value);
		}
	}

	public unsafe float Length
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_Length);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_Length) = value;
		}
	}

	public unsafe bool IsPartial
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_IsPartial);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_IsPartial) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public URoadNetNavigationPath()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public URoadNetNavigationPath(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static URoadNetNavigationPath()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/RoadNetNavigationRuntime.RoadNetNavigationPath");
	}

	protected URoadNetNavigationPath(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
