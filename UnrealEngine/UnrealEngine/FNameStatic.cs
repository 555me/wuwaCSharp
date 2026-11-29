using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace UnrealEngine;

public class FNameStatic
{
	private static ushort __Index_0;

	private static ushort __Index_1;

	private static ushort __Index_2;

	private static ushort __Index_3;

	private static ushort __Index_4;

	private static ushort __Index_5;

	private static ushort __Index_6;

	private static ushort __Index_7;

	private static ushort __Index_8;

	private static ushort __Index_9;

	private static ushort __Index_10;

	private static ushort __Index_11;

	private static ushort __Index_12;

	private static ushort __Index_13;

	private static ushort __Index_14;

	private static ushort __Index_15;

	private static ushort __Index_16;

	private static ushort __Index_17;

	private static ushort __Index_18;

	private static ushort __Index_19;

	private static ushort __Index_20;

	private static ushort __Index_21;

	private static ushort __Index_22;

	private static ushort __Index_23;

	private static ushort __Index_24;

	private static List<FName> LazyNames;

	public static FName OnActorBeginOverlap => GetLazyAnsi(ref __Index_0, 0, 19);

	public static FName OnActorEndOverlap => GetLazyAnsi(ref __Index_1, 19, 17);

	public static FName OnActorHit => GetLazyAnsi(ref __Index_2, 36, 10);

	public static FName OnBeginCursorOver => GetLazyAnsi(ref __Index_3, 46, 17);

	public static FName OnClicked => GetLazyAnsi(ref __Index_4, 63, 9);

	public static FName OnComponentActivated => GetLazyAnsi(ref __Index_5, 72, 20);

	public static FName OnComponentBeginOverlap => GetLazyAnsi(ref __Index_6, 92, 23);

	public static FName OnComponentBeginOverlapBlock => GetLazyAnsi(ref __Index_7, 115, 28);

	public static FName OnComponentBeginOverlapNoGcAlloc => GetLazyAnsi(ref __Index_8, 143, 32);

	public static FName OnComponentDeactivated => GetLazyAnsi(ref __Index_9, 175, 22);

	public static FName OnComponentEndOverlap => GetLazyAnsi(ref __Index_10, 197, 21);

	public static FName OnComponentHit => GetLazyAnsi(ref __Index_11, 218, 14);

	public static FName OnComponentSleep => GetLazyAnsi(ref __Index_12, 232, 16);

	public static FName OnComponentWake => GetLazyAnsi(ref __Index_13, 248, 15);

	public static FName OnConveyBase => GetLazyAnsi(ref __Index_14, 263, 12);

	public static FName OnDestroyed => GetLazyAnsi(ref __Index_15, 275, 11);

	public static FName OnEndCursorOver => GetLazyAnsi(ref __Index_16, 286, 15);

	public static FName OnEndPlay => GetLazyAnsi(ref __Index_17, 301, 9);

	public static FName OnInputTouchBegin => GetLazyAnsi(ref __Index_18, 310, 17);

	public static FName OnInputTouchEnd => GetLazyAnsi(ref __Index_19, 327, 15);

	public static FName OnInputTouchEnter => GetLazyAnsi(ref __Index_20, 342, 17);

	public static FName OnInputTouchLeave => GetLazyAnsi(ref __Index_21, 359, 17);

	public static FName OnPreDestroyed => GetLazyAnsi(ref __Index_22, 376, 14);

	public static FName OnReleased => GetLazyAnsi(ref __Index_23, 390, 10);

	public static FName SparseMulti1 => GetLazyAnsi(ref __Index_24, 400, 12);

	private static ReadOnlySpan<byte> NameInitUtf16 => ""u8;

	private static ReadOnlySpan<byte> NameLazyUtf16 => ""u8;

	private static ReadOnlySpan<byte> NameInitAnsi => ""u8;

	private static ReadOnlySpan<byte> NameLazyAnsi => "OnActorBeginOverlapOnActorEndOverlapOnActorHitOnBeginCursorOverOnClickedOnComponentActivatedOnComponentBeginOverlapOnComponentBeginOverlapBlockOnComponentBeginOverlapNoGcAllocOnComponentDeactivatedOnComponentEndOverlapOnComponentHitOnComponentSleepOnComponentWakeOnConveyBaseOnDestroyedOnEndCursorOverOnEndPlayOnInputTouchBeginOnInputTouchEndOnInputTouchEnterOnInputTouchLeaveOnPreDestroyedOnReleasedSparseMulti1"u8;

	static FNameStatic()
	{
		int num = 1;
		List<FName> list = new List<FName>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<FName> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = FName.NAME_None;
		LazyNames = list;
		_ = NameInitUtf16;
		_ = NameInitAnsi;
		_ = stackalloc char[1024];
	}

	private static FName GetLazyAnsi(ref ushort index, int offset, ushort length)
	{
		if (index != 0)
		{
			return LazyNames[index];
		}
		FName fName = new FName(NameLazyAnsi.Slice(offset, length));
		LazyNames.Add(fName);
		index = (ushort)(LazyNames.Count - 1);
		return fName;
	}

	private static FName GetLazyUtf16(ref ushort index, int offset, ushort length)
	{
		if (index != 0)
		{
			return LazyNames[index];
		}
		Span<char> buffer = stackalloc char[1024];
		FName fName = new FName(ToUtf16(NameLazyUtf16.Slice(offset, length), buffer));
		LazyNames.Add(fName);
		index = (ushort)(LazyNames.Count - 1);
		return fName;
	}

	private static ReadOnlySpan<char> ToUtf16(ReadOnlySpan<byte> utf8, Span<char> buffer)
	{
		return buffer[..Encoding.UTF8.GetChars(utf8, buffer)];
	}
}
