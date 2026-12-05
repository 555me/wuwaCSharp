using System;
using System.Numerics;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[StructLayout(LayoutKind.Explicit, Pack = 4, Size = 8)]
[UnrealBlittableStruct(UnrealReflectionPropertyTypeCode.UnrealBlittableStruct)]
[UnrealStructLayout(8, 4, UnrealReflectionPropertyTypeCode.UnrealBlittableStruct, PropertiesSize = 8)]
[UnrealObjectPath("/Script/KuroGameplay.KuroSceneTeamItem")]
public struct FKuroSceneTeamItem(int EntityId, bool IsMyRole) : IEqualityOperators<FKuroSceneTeamItem, FKuroSceneTeamItem, bool>, IEquatable<FKuroSceneTeamItem>, IUnrealScriptStruct
{
	[FieldOffset(0)]
	public int EntityId = EntityId;

	[FieldOffset(4)]
	public bool IsMyRole = IsMyRole;

	public const string __ObjectPath = "/Script/KuroGameplay.KuroSceneTeamItem";

	private static nint _ScriptStructPtr;

	public static bool operator ==(FKuroSceneTeamItem left, FKuroSceneTeamItem right)
	{
		if (left.EntityId == right.EntityId)
		{
			return left.IsMyRole == right.IsMyRole;
		}
		return false;
	}

	public static bool operator !=(FKuroSceneTeamItem left, FKuroSceneTeamItem right)
	{
		return !(left == right);
	}

	public bool Equals(FKuroSceneTeamItem other)
	{
		return this == other;
	}

	public override bool Equals(object? obj)
	{
		if (obj is FKuroSceneTeamItem other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(EntityId, IsMyRole);
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroGameplay.KuroSceneTeamItem", ref _ScriptStructPtr);
	}
}
