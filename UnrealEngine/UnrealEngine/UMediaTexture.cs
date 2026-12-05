using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/MediaAssets.MediaTexture")]
[UnrealStructLayout(4336, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 4336)]
public class UMediaTexture : UTexture, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/MediaAssets.MediaTexture";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_AutoClear;

	internal static int __PropertyOffset_ClearColor;

	internal static int __PropertyOffset_EnableGenMips;

	internal static int __PropertyOffset_NumMips;

	internal static int __PropertyOffset_NewStyleOutput;

	internal static int __PropertyOffset_CurrentAspectRatio;

	internal static int __PropertyOffset_MediaPlayer;

	public unsafe bool AutoClear
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_AutoClear);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_AutoClear) = value;
		}
	}

	public unsafe FLinearColor ClearColor
	{
		get
		{
			return *(FLinearColor*)(NativePtr + __PropertyOffset_ClearColor);
		}
		set
		{
			*(FLinearColor*)(NativePtr + __PropertyOffset_ClearColor) = value;
		}
	}

	public unsafe bool EnableGenMips
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_EnableGenMips);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_EnableGenMips) = value;
		}
	}

	public unsafe byte NumMips
	{
		get
		{
			return *(byte*)(NativePtr + __PropertyOffset_NumMips);
		}
		set
		{
			*(byte*)(NativePtr + __PropertyOffset_NumMips) = value;
		}
	}

	public unsafe bool NewStyleOutput
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_NewStyleOutput);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_NewStyleOutput) = value;
		}
	}

	public unsafe float CurrentAspectRatio
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_CurrentAspectRatio);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_CurrentAspectRatio) = value;
		}
	}

	public unsafe UMediaPlayer? MediaPlayer
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMediaPlayer>((void**)(NativePtr + __PropertyOffset_MediaPlayer));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_MediaPlayer), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UMediaTexture()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UMediaTexture(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetMediaPlayer(UMediaPlayer? NewMediaPlayer)
	{
		__SetMediaPlayer_Internal(NativePtr, NewMediaPlayer?.NativePtr ?? IntPtr.Zero);
	}

	public int GetWidth()
	{
		return __GetWidth_Internal(NativePtr);
	}

	public UMediaPlayer? GetMediaPlayer()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UMediaPlayer>(__GetMediaPlayer_Internal(NativePtr));
	}

	public int GetHeight()
	{
		return __GetHeight_Internal(NativePtr);
	}

	public float GetAspectRatio()
	{
		return __GetAspectRatio_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetMediaPlayer_Internal(nint @this, nint NewMediaPlayer);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetWidth_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetMediaPlayer_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetHeight_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetAspectRatio_Internal(nint @this);

	static UMediaTexture()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/MediaAssets.MediaTexture");
	}

	protected UMediaTexture(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
