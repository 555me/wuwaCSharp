using System;
using UnrealEngine;

public class SkillParam : ISkillParam
{
	public Entity? Target { get; set; }

	public AActor? TargetActor { get; set; }

	public string? SocketName { get; set; }

	public long? ContextId { get; set; }

	public string? Reason { get; set; }

	public int? MontageIndex { get; set; }

	public bool? CheckMultiSkill { get; set; }

	public int? NextSkillId { get; set; }

	public bool? IsAsync { get; set; }

	public Nullable ExtraTargetLocation { get; set; }

	public bool? SkipReplaceSkill { get; set; }
}
