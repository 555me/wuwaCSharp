using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroUtility.KuroMmapConfigLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroMmapConfigLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroUtility.KuroMmapConfigLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroMmapConfigLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroMmapConfigLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public unsafe static int UnmapConfig(string InPath, int PakChunkIndex)
	{
		FString InPath2 = FString.AllocTemp(InPath);
		int result = __UnmapConfig_Internal(in InPath2, PakChunkIndex);
		FString.NativeDestruct(&InPath2);
		return result;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int UnmapAllConfigs();

	public unsafe static bool MapConfig(string InPath, int PakChunkIndex, ref long OutPtr, ref long OutLength)
	{
		FString InPath2 = FString.AllocTemp(InPath);
		fixed (long* ptr = &OutPtr)
		{
			void* ptr2 = ptr;
			fixed (long* ptr3 = &OutLength)
			{
				void* ptr4 = ptr3;
				bool result = __MapConfig_Internal(in InPath2, PakChunkIndex, ref OutPtr, ref OutLength);
				FString.NativeDestruct(&InPath2);
				return result;
			}
		}
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __UnmapConfig_Internal(in FString InPath, int PakChunkIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __MapConfig_Internal(in FString InPath, int PakChunkIndex, ref long OutPtr, ref long OutLength);

	static UKuroMmapConfigLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroUtility.KuroMmapConfigLibrary");
	}

	protected UKuroMmapConfigLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
