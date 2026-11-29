using System;
using System.Numerics;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 1)]
[UnrealBlittableStruct(UnrealReflectionPropertyTypeCode.UnrealBlittableStruct)]
[UnrealStructLayout(1, 1, UnrealReflectionPropertyTypeCode.UnrealBlittableStruct, PropertiesSize = 1)]
[UnrealObjectPath("/Script/SequenceDialogue.DialogueStateStruct")]
public struct FDialogueStateStruct(EDialogueStateEnum State) : IEqualityOperators<FDialogueStateStruct, FDialogueStateStruct, bool>, IEquatable<FDialogueStateStruct>, IUnrealScriptStruct
{
	[FieldOffset(0)]
	public EDialogueStateEnum State = State;

	public const string __ObjectPath = "/Script/SequenceDialogue.DialogueStateStruct";

	private static nint _ScriptStructPtr;

	public static bool operator ==(FDialogueStateStruct left, FDialogueStateStruct right)
	{
		return left.State == right.State;
	}

	public static bool operator !=(FDialogueStateStruct left, FDialogueStateStruct right)
	{
		return !(left == right);
	}

	public bool Equals(FDialogueStateStruct other)
	{
		return this == other;
	}

	public override bool Equals(object? obj)
	{
		if (obj is FDialogueStateStruct other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(State);
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/SequenceDialogue.DialogueStateStruct", ref _ScriptStructPtr);
	}
}
