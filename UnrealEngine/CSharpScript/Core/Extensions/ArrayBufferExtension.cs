using System;
using System.Runtime.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Core.Extensions;

public static class ArrayBufferExtension
{
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public unsafe static byte[] ToByteArray(this FArrayBuffer buffer)
	{
		int num = (int)buffer.Length;
		byte[] array = new byte[num];
		new Span<byte>(buffer.Data, num).CopyTo(array);
		return array;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public unsafe static Span<byte> ToSpan(this FArrayBuffer buffer)
	{
		int length = (int)buffer.Length;
		return new Span<byte>(buffer.Data, length);
	}
}
