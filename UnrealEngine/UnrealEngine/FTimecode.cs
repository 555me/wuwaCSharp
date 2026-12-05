using System;
using System.Numerics;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[StructLayout(LayoutKind.Explicit, Pack = 4, Size = 20)]
[UnrealBlittableStruct(UnrealReflectionPropertyTypeCode.UnrealBlittableStruct)]
[UnrealStructLayout(20, 4, UnrealReflectionPropertyTypeCode.UnrealBlittableStruct, PropertiesSize = 20)]
[UnrealObjectPath("/Script/CoreUObject.Timecode")]
public struct FTimecode(int Hours, int Minutes, int Seconds, int Frames, bool bDropFrameFormat) : IEqualityOperators<FTimecode, FTimecode, bool>, IEquatable<FTimecode>, IUnrealScriptStruct
{
	[FieldOffset(0)]
	public int Hours = Hours;

	[FieldOffset(4)]
	public int Minutes = Minutes;

	[FieldOffset(8)]
	public int Seconds = Seconds;

	[FieldOffset(12)]
	public int Frames = Frames;

	[FieldOffset(16)]
	public bool bDropFrameFormat = bDropFrameFormat;

	public const string __ObjectPath = "/Script/CoreUObject.Timecode";

	private static nint _ScriptStructPtr;

	public static bool operator ==(FTimecode left, FTimecode right)
	{
		if (left.Hours == right.Hours && left.Minutes == right.Minutes && left.Seconds == right.Seconds && left.Frames == right.Frames)
		{
			return left.bDropFrameFormat == right.bDropFrameFormat;
		}
		return false;
	}

	public static bool operator !=(FTimecode left, FTimecode right)
	{
		return !(left == right);
	}

	public bool Equals(FTimecode other)
	{
		return this == other;
	}

	public override bool Equals(object? obj)
	{
		if (obj is FTimecode other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(Hours, Minutes, Seconds, Frames, bDropFrameFormat);
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/CoreUObject.Timecode", ref _ScriptStructPtr);
	}
}
