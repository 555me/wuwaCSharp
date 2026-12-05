using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter;
using UnrealEngine;

public class IConcomitantInheritContext
{
	public bool SkillInterrupt;

	public bool HitInterrupt;

	public bool OtherInterrupt;

	public List<long> NewSkillIds = new List<long>();

	public EConcomitantDurationType ConcomitantDurationType;

	public float Duration;

	public long StartCue;

	public long EndCue;

	public int SummonIndex;

	public long BuffId;

	public long? PreMessage;

	public int? SkillId;

	public TimerHandle? TimerHandle;

	public UAnimMontage? CurrentMontage;

	public Action<UAnimMontage?, bool>? OnMontageEnded;

	public CharacterAnimationComponent? SummonAnimComp;
}
