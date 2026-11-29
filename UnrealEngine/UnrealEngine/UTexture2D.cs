using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.Texture2D")]
[UnrealStructLayout(4256, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 4256)]
public class UTexture2D : UTexture, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.Texture2D";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_LevelIndex;

	internal static int __PropertyOffset_FirstResourceMemMip;

	internal static int __PropertyOffset_bTemporarilyDisableStreaming;

	internal static byte __PropertyMask_bTemporarilyDisableStreaming;

	internal static int __PropertyOffset_ImportedSize;

	internal static int __PropertyOffset_LandscapeTextureEditorMipsAndMeshRequiredMips;

	public unsafe int LevelIndex
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_LevelIndex);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_LevelIndex) = value;
		}
	}

	public unsafe int FirstResourceMemMip
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_FirstResourceMemMip);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_FirstResourceMemMip) = value;
		}
	}

	public unsafe bool bTemporarilyDisableStreaming
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bTemporarilyDisableStreaming) & __PropertyMask_bTemporarilyDisableStreaming) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bTemporarilyDisableStreaming) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bTemporarilyDisableStreaming) & ~__PropertyMask_bTemporarilyDisableStreaming) | (value ? __PropertyMask_bTemporarilyDisableStreaming : 0));
		}
	}

	public unsafe FIntPoint ImportedSize
	{
		get
		{
			return *(FIntPoint*)(NativePtr + __PropertyOffset_ImportedSize);
		}
		set
		{
			*(FIntPoint*)(NativePtr + __PropertyOffset_ImportedSize) = value;
		}
	}

	public unsafe byte LandscapeTextureEditorMipsAndMeshRequiredMips
	{
		get
		{
			return *(byte*)(NativePtr + __PropertyOffset_LandscapeTextureEditorMipsAndMeshRequiredMips);
		}
		set
		{
			*(byte*)(NativePtr + __PropertyOffset_LandscapeTextureEditorMipsAndMeshRequiredMips) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UTexture2D()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UTexture2D(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public int Blueprint_GetSizeY()
	{
		return __Blueprint_GetSizeY_Internal(NativePtr);
	}

	public int Blueprint_GetSizeX()
	{
		return __Blueprint_GetSizeX_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __Blueprint_GetSizeY_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __Blueprint_GetSizeX_Internal(nint @this);

	static UTexture2D()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.Texture2D");
	}

	protected UTexture2D(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
