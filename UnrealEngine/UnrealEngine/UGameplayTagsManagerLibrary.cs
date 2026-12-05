using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroUtility.GameplayTagsManagerLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UGameplayTagsManagerLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroUtility.GameplayTagsManagerLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UGameplayTagsManagerLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UGameplayTagsManagerLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public unsafe static string GetOriginalTag(in FName TagName)
	{
		fixed (FName* ptr = &TagName)
		{
			void* ptr2 = ptr;
			return FString.ToStringAndDeleteNativePtr(__GetOriginalTag_Internal(in TagName));
		}
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetOriginalTag_Internal(in FName TagName);

	static UGameplayTagsManagerLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroUtility.GameplayTagsManagerLibrary");
	}

	protected UGameplayTagsManagerLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
