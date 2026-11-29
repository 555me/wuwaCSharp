using System.Runtime.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Typing;

public class FuncOpenLibrary
{
	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void SetFirstTimestamp_Internal(uint timestamp);

	public static void SetFirstTimestamp(long timestamp)
	{
		SetFirstTimestamp_Internal((uint)timestamp);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void TryOpen_Internal(ref FArrayBuffer view);

	public static void TryOpen(ref FArrayBuffer view)
	{
		TryOpen_Internal(ref view);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FArrayBuffer GetEBuffer_Internal();

	public static FArrayBuffer GetEBuffer()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return GetEBuffer_Internal();
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void FreeArrayBuffer_Internal(ref FArrayBuffer view);

	public static void FreeArrayBuffer(ref FArrayBuffer view)
	{
		FreeArrayBuffer_Internal(ref view);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void SetIsCheckEncrypt_Internal(string str);

	public static void SetIsCheckEncrypt(string str)
	{
		SetIsCheckEncrypt_Internal(str);
	}
}
