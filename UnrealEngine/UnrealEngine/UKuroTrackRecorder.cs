#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroAnim.KuroTrackRecorder")]
[UnrealStructLayout(304, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 304)]
public class UKuroTrackRecorder : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroAnim.KuroTrackRecorder";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_TargetActor;

	internal static int __PropertyOffset_CachedComponents;

	private TArray<UActorComponent>? _CachedComponents;

	public unsafe AActor? TargetActor
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AActor>((void**)(NativePtr + __PropertyOffset_TargetActor));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_TargetActor), value);
		}
	}

	public TArray<UActorComponent> CachedComponents
	{
		get
		{
			FastCheckIsValid();
			return _CachedComponents ?? (_CachedComponents = new TArray<UActorComponent>(NativePtr + __PropertyOffset_CachedComponents, this));
		}
		set
		{
			CachedComponents.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroTrackRecorder()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroTrackRecorder(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public AActor? GetShadow()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__GetShadow_Internal(NativePtr));
	}

	public FGuid GetMainGuid()
	{
		return __GetMainGuid_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetShadow_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FGuid __GetMainGuid_Internal(nint @this);

	static UKuroTrackRecorder()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroAnim.KuroTrackRecorder");
	}

	protected UKuroTrackRecorder(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
