#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.PostProcessComponent")]
[UnrealStructLayout(3248, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 3248)]
public class UPostProcessComponent : USceneComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.PostProcessComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Settings;

	private FPostProcessSettings? _Settings;

	internal static int __PropertyOffset_Priority;

	internal static int __PropertyOffset_BlendRadius;

	internal static int __PropertyOffset_BlendWeight;

	internal static int __PropertyOffset_bEnabled;

	internal static byte __PropertyMask_bEnabled;

	internal static int __PropertyOffset_bUnbound;

	internal static byte __PropertyMask_bUnbound;

	internal static int __PropertyOffset_bIsUISceneRendering;

	internal static byte __PropertyMask_bIsUISceneRendering;

	internal static int __PropertyOffset_bIsEffectVolume;

	internal static byte __PropertyMask_bIsEffectVolume;

	internal static int __PropertyOffset_CustomCullFlag;

	public FPostProcessSettings Settings
	{
		get
		{
			FastCheckIsValid();
			return _Settings ?? (_Settings = new FPostProcessSettings(NativePtr + __PropertyOffset_Settings, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FPostProcessSettings.StaticStruct(), NativePtr + __PropertyOffset_Settings, value.NativePtr);
		}
	}

	public unsafe float Priority
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_Priority);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_Priority) = value;
		}
	}

	public unsafe float BlendRadius
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_BlendRadius);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_BlendRadius) = value;
		}
	}

	public unsafe float BlendWeight
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_BlendWeight);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_BlendWeight) = value;
		}
	}

	public unsafe bool bEnabled
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bEnabled) & __PropertyMask_bEnabled) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bEnabled) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bEnabled) & ~__PropertyMask_bEnabled) | (value ? __PropertyMask_bEnabled : 0));
		}
	}

	public unsafe bool bUnbound
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUnbound) & __PropertyMask_bUnbound) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUnbound) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUnbound) & ~__PropertyMask_bUnbound) | (value ? __PropertyMask_bUnbound : 0));
		}
	}

	public unsafe bool bIsUISceneRendering
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bIsUISceneRendering) & __PropertyMask_bIsUISceneRendering) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bIsUISceneRendering) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bIsUISceneRendering) & ~__PropertyMask_bIsUISceneRendering) | (value ? __PropertyMask_bIsUISceneRendering : 0));
		}
	}

	public unsafe bool bIsEffectVolume
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bIsEffectVolume) & __PropertyMask_bIsEffectVolume) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bIsEffectVolume) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bIsEffectVolume) & ~__PropertyMask_bIsEffectVolume) | (value ? __PropertyMask_bIsEffectVolume : 0));
		}
	}

	public unsafe int CustomCullFlag
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_CustomCullFlag);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_CustomCullFlag) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UPostProcessComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UPostProcessComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetPriority(float InPriority)
	{
		__SetPriority_Internal(NativePtr, InPriority);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetPriority_Internal(nint @this, float InPriority);

	static UPostProcessComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.PostProcessComponent");
	}

	protected UPostProcessComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
