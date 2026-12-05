#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroAudio.KuroAudioEnvironmentSubsystem")]
[UnrealStructLayout(1920, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1920)]
public class UKuroAudioEnvironmentSubsystem : UWorldSubsystem, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroAudio.KuroAudioEnvironmentSubsystem";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public static nint __EnvironmentUpdatedDelegate__DelegateSignature_NativeFunctionPtr;

	internal static int __PropertyOffset_EnvironmentUpdatedDelegate;

	private FEnvironmentUpdatedDelegate? _EnvironmentUpdatedDelegate;

	public FEnvironmentUpdatedDelegate EnvironmentUpdatedDelegate
	{
		get
		{
			FastCheckIsValid();
			return _EnvironmentUpdatedDelegate ?? (_EnvironmentUpdatedDelegate = new FEnvironmentUpdatedDelegate(NativePtr + __PropertyOffset_EnvironmentUpdatedDelegate, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_EnvironmentUpdatedDelegate, value?.NativePtr ?? 0);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroAudioEnvironmentSubsystem()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroAudioEnvironmentSubsystem(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public TMap<string, string> GetEnvironmentStates(in FVector Location)
	{
		return new TMap<string, string>(__GetEnvironmentStates_Internal(NativePtr, in Location), null);
	}

	public FKuroAudioEnvironmentInfo GetEnvironmentInfo_MusicCompatible(in FVector Location)
	{
		return new FKuroAudioEnvironmentInfo(__GetEnvironmentInfo_MusicCompatible_Internal(NativePtr, in Location), null);
	}

	public FKuroAudioEnvironmentInfo GetEnvironmentInfo(in FVector Location)
	{
		return new FKuroAudioEnvironmentInfo(__GetEnvironmentInfo_Internal(NativePtr, in Location), null);
	}

	public void DynamicReverbTrace(in FVector Location, bool bForceUpdate = false)
	{
		__DynamicReverbTrace_Internal(NativePtr, in Location, bForceUpdate);
	}

	public void DynamicReverbReset()
	{
		__DynamicReverbReset_Internal(NativePtr);
	}

	public void DynamicReverbApply()
	{
		__DynamicReverbApply_Internal(NativePtr);
	}

	public void D_DynamicReverbTrace(in FVectorDouble Location, bool bForceUpdate = false)
	{
		__D_DynamicReverbTrace_Internal(NativePtr, in Location, bForceUpdate);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetEnvironmentStates_Internal(nint @this, in FVector Location);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetEnvironmentInfo_MusicCompatible_Internal(nint @this, in FVector Location);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetEnvironmentInfo_Internal(nint @this, in FVector Location);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DynamicReverbTrace_Internal(nint @this, in FVector Location, bool bForceUpdate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DynamicReverbReset_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DynamicReverbApply_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __D_DynamicReverbTrace_Internal(nint @this, in FVectorDouble Location, bool bForceUpdate);

	static UKuroAudioEnvironmentSubsystem()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroAudio.KuroAudioEnvironmentSubsystem");
	}

	protected UKuroAudioEnvironmentSubsystem(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
