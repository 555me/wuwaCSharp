using System;
using UnrealEngine;

public interface ISkillParam
{
	Entity? Target { get; set; }

	AActor? TargetActor { get; set; }

	string? SocketName { get; set; }

	long? ContextId { get; set; }

	string? Reason { get; set; }

	int? MontageIndex { get; set; }

	bool? CheckMultiSkill { get; set; }

	int? NextSkillId { get; set; }

	bool? IsAsync { get; set; }

	Nullable ExtraTargetLocation { get; set; }

	bool? SkipReplaceSkill { get; set; }
}
