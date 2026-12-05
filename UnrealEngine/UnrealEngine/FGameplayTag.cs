using System;
using System.Numerics;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[StructLayout(LayoutKind.Explicit, Pack = 4, Size = 12)]
[HasGetTypeHash]
[UnrealBlittableStruct(UnrealReflectionPropertyTypeCode.UnrealBlittableStruct)]
[UnrealStructLayout(12, 4, UnrealReflectionPropertyTypeCode.UnrealBlittableStruct, PropertiesSize = 12)]
[UnrealObjectPath("/Script/GameplayTags.GameplayTag")]
public struct FGameplayTag(FName TagName) : IEqualityOperators<FGameplayTag, FGameplayTag, bool>, IEquatable<FGameplayTag>, IUnrealScriptStruct
{
	[FieldOffset(0)]
	public readonly FName TagName = TagName;

	public const string __ObjectPath = "/Script/GameplayTags.GameplayTag";

	private static nint _ScriptStructPtr;

	public static bool operator ==(FGameplayTag left, FGameplayTag right)
	{
		return left.TagName == right.TagName;
	}

	public static bool operator !=(FGameplayTag left, FGameplayTag right)
	{
		return !(left == right);
	}

	public bool Equals(FGameplayTag other)
	{
		return this == other;
	}

	public override bool Equals(object? obj)
	{
		if (obj is FGameplayTag other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(TagName);
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/GameplayTags.GameplayTag", ref _ScriptStructPtr);
	}
}
