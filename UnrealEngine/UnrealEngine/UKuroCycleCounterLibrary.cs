using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroUtility.KuroCycleCounterLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroCycleCounterLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroUtility.KuroCycleCounterLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroCycleCounterLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroCycleCounterLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void StopCycleCounter();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void StartCycleCounterByName(in FName StatName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void StartCycleCounter(int StatIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void InitializeEnvironment();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void DestroyEnvironment();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int CreateCycleCounter(in FName StatName);

	static UKuroCycleCounterLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroUtility.KuroCycleCounterLibrary");
	}

	protected UKuroCycleCounterLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
