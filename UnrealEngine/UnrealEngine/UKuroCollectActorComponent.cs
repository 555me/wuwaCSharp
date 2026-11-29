using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroUtility.KuroCollectActorComponent")]
[UnrealStructLayout(208, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 208)]
public class UKuroCollectActorComponent : UActorComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroUtility.KuroCollectActorComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_CollectActorType;

	public unsafe ECollectActorType CollectActorType
	{
		get
		{
			return *(ECollectActorType*)(NativePtr + __PropertyOffset_CollectActorType);
		}
		set
		{
			*(ECollectActorType*)(NativePtr + __PropertyOffset_CollectActorType) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroCollectActorComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroCollectActorComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void RemoveCollectActorComponentInEditor()
	{
		__RemoveCollectActorComponentInEditor_Internal(NativePtr);
	}

	public static AActor? GetActorWithTag(FName Tag, ECollectActorType Type)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__GetActorWithTag_Internal(Tag, Type));
	}

	public static void GetActorsWithTag(FName Tag, ECollectActorType Type, ref TArray<AActor>? OutResult)
	{
		__GetActorsWithTag_Internal(Tag, Type, (OutResult ?? new TArray<AActor>()).NativePtr);
	}

	public void AddCollectActorComponentInEditor()
	{
		__AddCollectActorComponentInEditor_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RemoveCollectActorComponentInEditor_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetActorWithTag_Internal(FName Tag, ECollectActorType Type);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetActorsWithTag_Internal(FName Tag, ECollectActorType Type, nint OutResult);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddCollectActorComponentInEditor_Internal(nint @this);

	static UKuroCollectActorComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroUtility.KuroCollectActorComponent");
	}

	protected UKuroCollectActorComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
