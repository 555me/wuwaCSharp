using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Capability;

public static class CapabilityCommonDefine
{
	public enum ECapabilityState
	{
		Inactive,
		Deactivated,
		Active,
		Blocked
	}

	public enum ECapabilityDebugEvent
	{
		Setup,
		PreTick,
		ShouldActivate,
		ShouldDeactivate,
		OnActivated,
		OnDeactivated,
		TickActive,
		Blocked,
		Unblocked,
		Interrupted
	}

	public static readonly IReadOnlyDictionary<ETickingGroup, string> ueTickingGroupName = new Dictionary<ETickingGroup, string>
	{
		[(ETickingGroup)0] = "PrePhysics",
		[(ETickingGroup)1] = "StartPhysics",
		[(ETickingGroup)2] = "DuringPhysics",
		[(ETickingGroup)3] = "EndPhysics",
		[(ETickingGroup)4] = "PostPhysics",
		[(ETickingGroup)5] = "PostUpdateWork",
		[(ETickingGroup)6] = "LastDemotable",
		[(ETickingGroup)7] = "NewlySpawned",
		[(ETickingGroup)8] = "MAX"
	};

	public const string CAPABILITY_DEBUG_KEY = "Capability";
}
